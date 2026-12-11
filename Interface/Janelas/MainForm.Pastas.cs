using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

partial class MainForm
{
    void AtualizarCaminhoPasta(string antigo, string novo)
    {
        string Trocar(string caminho) => Caminhos.SubstituirPrefixo(caminho, antigo, novo);

        for (int i = 0; i < pastasLb.Items.Count; i++)
        {
            var atual = (string)pastasLb.Items[i];
            var trocado = Trocar(atual);
            if (trocado != atual)
                pastasLb.Items[i] = trocado;
        }

        foreach (var pr in resultado)
            if (!pr.Avulsos)
                pr.Pasta = Trocar(pr.Pasta);

        foreach (var g in grupos)
            if (!g.Avulsos)
                g.Pasta = Trocar(g.Pasta);

        foreach (var nota in todasNotas)
            nota.Arquivo = Trocar(nota.Arquivo);

        AtualizarPastas();
    }

    // ---------- Totais ----------

    // Atualiza contagens, totais e cores conforme as notas marcadas
    void Recalcular()
    {
        int iNotas = detalhes.Columns.Contains("notas") ? detalhes.Columns["notas"]!.Index : -1;
        int iTotal = detalhes.Columns.Contains("total") ? detalhes.Columns["total"]!.Index : -1;

        foreach (var grupo in grupos)
        {
            foreach (var linha in grupo.Linhas)
                linha.DefaultCellStyle.ForeColor =
                    ((NotaXml)linha.Tag!).Marcada ? Color.Empty : Cl.Desabilitado; // vazio = cor normal da coluna

            var (marcadas, soma) = Totais.Contar(grupo.Linhas.Select(l => (NotaXml)l.Tag!));
            if (grupo.Cabecalho != null)
            {
                if (iNotas >= 0) grupo.Cabecalho.Cells[iNotas].Value = marcadas.ToString(Cultura.PtBr);
                if (iTotal >= 0) grupo.Cabecalho.Cells[iTotal].Value = soma.ToString("N2", Cultura.PtBr);
            }
        }

        // Total geral: cada nota (arquivo) conta uma vez, mesmo se aparecer em duas pastas.
        // Pastas concluídas continuam entrando na soma.
        var (quantidade, total) = Totais.Contar(todasNotas);
        campoNotas.Text = "Notas somadas: " + quantidade.ToString(Cultura.PtBr);
        campoTotal.Text = "Total geral: R$ " + total.ToString("N2", Cultura.PtBr);

        detalhes.Invalidate();
    }

    void MostrarResultados()
    {
        detalhes.Visible = temResultados;
        vazioLbl.Visible = !temResultados;
        if (!temResultados)
        {
            campoNotas.Text = "Notas somadas: –";
            campoTotal.Text = "Total geral: –";
        }
    }

    // ---------- Lista de pastas e arquivos ----------

    // Um item que termina em .xml é um arquivo avulso; qualquer outro é uma pasta

    void DesenharPasta(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= pastasLb.Items.Count)
            return;

        var caminho = (string)pastasLb.Items[e.Index];
        bool selecionada = (e.State & DrawItemState.Selected) != 0;
        var g = e.Graphics;
        var area = e.Bounds;

        using (var fundo = new SolidBrush(selecionada ? Cl.Selecao : pastasLb.BackColor))
            g.FillRectangle(fundo, area);

        Icones.Desenhar(g, Caminhos.EhArquivo(caminho) ? Icones.Documento : Icones.Pasta, area.X + 3, area.Y + (area.Height - 16) / 2);
        TextRenderer.DrawText(g, Caminhos.NomeCurto(caminho), pastasLb.Font,
            new Rectangle(area.X + 24, area.Y, Math.Max(10, area.Width - 26), area.Height),
            selecionada ? Color.White : Color.Black, FlagsEsq);

        if ((e.State & DrawItemState.Focus) != 0)
            e.DrawFocusRectangle();
    }

    // Dica amarela com o caminho completo do item sob o mouse
    void ListaMouseMove(object? sender, MouseEventArgs e)
    {
        int i = pastasLb.IndexFromPoint(e.Location);
        if (i >= 0 && !pastasLb.GetItemRectangle(i).Contains(e.Location))
            i = -1;
        if (i == dicaIndice)
            return;

        dicaIndice = i;
        dicaCaminho.SetToolTip(pastasLb, i >= 0 ? (string)pastasLb.Items[i] : "");
    }

    // Mostra a lista de pastas e arquivos em 1, 2 ou 3 colunas (Opções > Aparência)
    void AjustarColunasLista()
    {
        int n = Math.Clamp(cfg.ColunasPastas, 1, 3);
        pastasLb.MultiColumn = n > 1;
        if (n > 1)
            pastasLb.ColumnWidth = Math.Max(90, (pastasLb.ClientSize.Width - 4) / n);
        pastasLb.Invalidate();
    }

    void AtualizarPastas()
    {
        int n = pastasLb.Items.Count;
        grupoPastas.Text = n == 0 ? "Pastas e arquivos" : $"Pastas e arquivos ({n})";
        vazioPastasLbl.Visible = n == 0;
        removerBtn.Enabled = n > 0;
        limparBtn.Enabled = n > 0;
        dicaIndice = -2;
    }

    void AdicionarPastas(object? sender, EventArgs e)
    {
        // Seletor do Explorador com seleção múltipla (Ctrl / Shift)
        var dlg = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Escolha uma ou mais pastas com os XMLs",
            Multiselect = true
        };

        if (ultimaPasta != null && Directory.Exists(ultimaPasta))
            dlg.InitialDirectory = ultimaPasta;

        if (dlg.ShowDialog() != true)
            return;

        foreach (var pasta in dlg.FolderNames)
            AdicionarNaLista(pasta);
    }

    // Escolher arquivos XML avulsos (não precisa ser uma pasta inteira)
    void AdicionarXmls(object? sender, EventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Escolha um ou mais arquivos XML",
            Filter = "Arquivos XML (*.xml)|*.xml|Todos os arquivos (*.*)|*.*",
            Multiselect = true
        };

        if (ultimaPasta != null && Directory.Exists(ultimaPasta))
            dlg.InitialDirectory = ultimaPasta;

        if (dlg.ShowDialog() != true)
            return;

        int ignorados = 0;
        foreach (var arquivo in dlg.FileNames)
        {
            if (Caminhos.EhArquivo(arquivo))
                AdicionarNaLista(arquivo);
            else
                ignorados++;
        }

        if (ignorados > 0)
            Aviso($"{ignorados} arquivo(s) foram ignorados: só arquivos com a extensão .xml podem ser adicionados.");
    }

    void AdicionarNaLista(string caminho)
    {
        // Guarda a pasta onde o item está, para a próxima janela abrir ao lado dele
        ultimaPasta = Caminhos.EhArquivo(caminho)
            ? Path.GetDirectoryName(caminho)
            : Path.GetDirectoryName(caminho.TrimEnd('\\', '/')) ?? caminho;

        bool jaExiste = pastasLb.Items.Cast<string>()
            .Any(p => string.Equals(p, caminho, StringComparison.OrdinalIgnoreCase));
        if (!jaExiste)
            pastasLb.Items.Add(caminho);
        AtualizarPastas();
    }

    void RemoverSelecionadas()
    {
        foreach (var item in pastasLb.SelectedItems.Cast<object>().ToList())
            pastasLb.Items.Remove(item);
        AtualizarPastas();
    }

    // ---------- Arrastar pastas e XMLs do Explorador ----------

    void HabilitarArrastar(Control c)
    {
        c.AllowDrop = true;
        c.DragEnter += ArrastarEntrar;
        c.DragLeave += ArrastarSair;
        c.DragDrop += ArrastarSoltar;
    }

    void ArrastarEntrar(object? sender, DragEventArgs e)
    {
        bool arquivos = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
        e.Effect = arquivos ? DragDropEffects.Copy : DragDropEffects.None;
        DestacarZonaDeSoltar(arquivos);
    }

    void ArrastarSair(object? sender, EventArgs e) => DestacarZonaDeSoltar(false);

    void ArrastarSoltar(object? sender, DragEventArgs e)
    {
        DestacarZonaDeSoltar(false);
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] caminhos)
            return;

        foreach (var caminho in caminhos)
            if (Directory.Exists(caminho) || (File.Exists(caminho) && Caminhos.EhArquivo(caminho))) // ignora outros tipos de arquivo
                AdicionarNaLista(caminho);
    }

    // A lista fica amarelada enquanto você arrasta algo por cima
    void DestacarZonaDeSoltar(bool ativo)
    {
        var cor = ativo ? Cl.Dica : Color.White;
        if (pastasLb.BackColor == cor)
            return;
        pastasLb.BackColor = cor;
        vazioPastasLbl.BackColor = cor;
        pastasLb.Invalidate();
    }
}
