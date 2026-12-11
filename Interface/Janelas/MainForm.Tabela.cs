using System.Reflection;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

partial class MainForm
{
    // ---------- Tabela: estilo e colunas ----------

    static void EstilizarGrade(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.AllowUserToAddRows = false;
        g.AllowUserToResizeRows = false;
        g.AllowUserToOrderColumns = true;   // arrastar os títulos reordena as colunas
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.GridColor = Cl.Face;
        g.CellBorderStyle = DataGridViewCellBorderStyle.None;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised; // cabeçalho com relevo 3D
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.Visible = false;

        var cab = g.ColumnHeadersDefaultCellStyle;
        cab.BackColor = Cl.Face;
        cab.ForeColor = Color.Black;
        cab.SelectionBackColor = Cl.Face;
        cab.SelectionForeColor = Color.Black;
        cab.Alignment = DataGridViewContentAlignment.MiddleLeft;
        cab.Padding = new Padding(4, 0, 4, 0);

        var cel = g.DefaultCellStyle;
        cel.BackColor = Color.White;
        cel.ForeColor = Color.Black;
        cel.SelectionForeColor = Color.White;
        cel.Padding = new Padding(4, 0, 4, 0);

        // Menos cintilação ao desenhar células personalizadas
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?
            .SetValue(g, true);
    }

    // Parte do estilo que depende das Opções (fonte, altura, cor de seleção)
    void AplicarEstiloGrade()
    {
        detalhes.Font = Cl.Fonte;
        detalhes.ColumnHeadersDefaultCellStyle.Font = Cl.Fonte;
        detalhes.ColumnHeadersHeight = cfg.AlturaLinha + 2;
        detalhes.RowTemplate.Height = cfg.AlturaLinha;
        detalhes.DefaultCellStyle.SelectionBackColor = Cl.Selecao;
        pastasLb.ItemHeight = Math.Max(20, cfg.AlturaLinha);
    }

    void LimparTabela()
    {
        montandoColunas = true;
        try
        {
            detalhes.Rows.Clear();
            detalhes.Columns.Clear();
        }
        finally
        {
            montandoColunas = false;
        }
        grupos.Clear();
    }

    // Cria as colunas conforme as Opções (a primeira, "Pasta / nota", sempre existe e fica fixa)
    void MontarColunas()
    {
        montandoColunas = true;
        try
        {
            idsColunas.Clear();

            void Adicionar(string id, string titulo, float peso, DataGridViewContentAlignment? alinhamento = null, Color? cor = null)
            {
                int i = detalhes.Columns.Add(id, titulo);
                var coluna = detalhes.Columns[i];
                coluna.FillWeight = cfg.LarguraColunas.TryGetValue(id, out var salvo) && salvo > 0 ? salvo : peso;
                coluna.SortMode = DataGridViewColumnSortMode.Programmatic; // a ordenação é feita pelo programa (respeita os grupos)
                if (alinhamento is DataGridViewContentAlignment a)
                {
                    coluna.HeaderCell.Style.Alignment = a;
                    coluna.DefaultCellStyle.Alignment = a;
                }
                if (cor is Color c)
                    coluna.DefaultCellStyle.ForeColor = c;
                idsColunas.Add(id);
            }

            Adicionar("doc", "Pasta / nota", 260);
            if (cfg.ColNotas) Adicionar("notas", "Notas", 60, DataGridViewContentAlignment.MiddleCenter, Cl.Selecao);
            if (cfg.ColEmissao) Adicionar("emissao", "Emissão", 90);
            if (cfg.ColCliente) Adicionar("cliente", "Cliente destino", 240);
            if (cfg.ColCidade) Adicionar("cidade", "Cidade destino", 150);
            foreach (var extra in cfg.Extras.Where(x => x.Visivel))
                Adicionar("x:" + extra.Id, extra.Titulo, 120, extra.Numerica ? DataGridViewContentAlignment.MiddleRight : null);
            if (cfg.ColValor) Adicionar("total", "Valor (R$)", 110, DataGridViewContentAlignment.MiddleRight, Cl.Verde);

            detalhes.Columns["doc"]!.Frozen = true; // não deixa a primeira coluna sair do lugar

            // ordem escolhida (arrastando os títulos ou pelas Opções)
            int posicao = 1;
            foreach (var id in cfg.IdsEmOrdem())
                if (detalhes.Columns.Contains(id))
                    detalhes.Columns[id]!.DisplayIndex = posicao++;

            // seta de ordenação no título da coluna escolhida
            foreach (DataGridViewColumn coluna in detalhes.Columns)
                coluna.HeaderCell.SortGlyphDirection = SortOrder.None;
            if (ordenarPor != null && detalhes.Columns.Contains(ordenarPor))
                detalhes.Columns[ordenarPor]!.HeaderCell.SortGlyphDirection = crescente ? SortOrder.Ascending : SortOrder.Descending;
            else
                ordenarPor = null;
        }
        finally
        {
            montandoColunas = false;
        }
    }

    // Depois de arrastar a borda de uma coluna: guarda a largura (em pixels) de cada coluna e a usa como "peso".
    // (Sem isso, o DataGridView volta às larguras antigas na próxima vez que recalcula o layout.)
    // Só é chamado quando o usuário mexe numa coluna: guardar a cada remontagem faria as colunas crescerem aos poucos.
    void FixarLarguras()
    {
        if (detalhes.Columns.Count == 0 || !detalhes.Visible || detalhes.ClientSize.Width < 300)
            return;

        // primeiro lê todas as larguras; só depois muda os pesos (cada mudança recalcula o layout)
        var larguras = detalhes.Columns.Cast<DataGridViewColumn>()
            .Select(c => (Coluna: c, Largura: c.Width))
            .ToList();

        foreach (var item in larguras)
        {
            item.Coluna.FillWeight = Math.Max(1, item.Largura);
            cfg.LarguraColunas[item.Coluna.Name] = item.Largura;
        }
        pesosAlterados = true;
    }

    void SalvarPesosSeAlterados()
    {
        if (!pesosAlterados)
            return;
        pesosAlterados = false;
        armazenamento.Salvar(cfg);
    }

    // ----- linha-guia vertical ao arrastar a borda de uma coluna -----

    void TabelaMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;

        if (NaBordaDeColuna(e.Location))
        {
            guiaX = e.X;
            detalhes.Invalidate();
        }
    }

    // O ponto está sobre a borda direita de alguma coluna, na faixa dos títulos?
    bool NaBordaDeColuna(Point p)
    {
        if (detalhes.Columns.Count == 0 || p.Y < 0 || p.Y >= detalhes.ColumnHeadersHeight)
            return false;

        foreach (DataGridViewColumn coluna in detalhes.Columns)
        {
            if (!coluna.Visible)
                continue;
            var area = detalhes.GetColumnDisplayRectangle(coluna.Index, false);
            if (area.Width > 0 && Math.Abs(area.Right - p.X) <= 3)
                return true;
        }
        return false;
    }

    void TabelaMouseMoveGuia(object? sender, MouseEventArgs e)
    {
        if (guiaX < 0)
            return;

        int antigo = guiaX;
        guiaX = Math.Clamp(e.X, 0, detalhes.ClientSize.Width - 1);
        detalhes.Invalidate(new Rectangle(antigo - 2, 0, 5, detalhes.Height));
        detalhes.Invalidate(new Rectangle(guiaX - 2, 0, 5, detalhes.Height));
    }

    void TabelaMouseUp(object? sender, MouseEventArgs e)
    {
        if (guiaX >= 0)
        {
            guiaX = -1;
            detalhes.Invalidate();
            FixarLarguras();
        }
        SalvarPesosSeAlterados();
    }

    void TabelaPaint(object? sender, PaintEventArgs e)
    {
        if (guiaX < 0)
            return;
        using var caneta = new Pen(Color.FromArgb(64, 64, 64), 2);
        e.Graphics.DrawLine(caneta, guiaX, 0, guiaX, detalhes.ClientSize.Height);
    }

    // Tira o destaque azul da tabela (nenhuma linha fica selecionada sem o usuário pedir)
    void LimparSelecao()
    {
        detalhes.ClearSelection();
        detalhes.CurrentCell = null;
    }

    // O usuário arrastou um título de coluna: guarda a nova ordem
    void ColunaReordenada(object? sender, DataGridViewColumnEventArgs e)
    {
        if (montandoColunas || !temResultados)
            return;

        var todos = cfg.IdsEmOrdem();
        var visiveis = detalhes.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Name != "doc")
            .OrderBy(c => c.DisplayIndex)
            .Select(c => c.Name)
            .ToList();

        // as colunas ocultas continuam onde estavam; só as visíveis trocam de lugar entre si
        var fila = new Queue<string>(visiveis);
        var novo = new List<string>();
        foreach (var id in todos)
            novo.Add(detalhes.Columns.Contains(id) && fila.Count > 0 ? fila.Dequeue() : id);

        cfg.OrdemColunas = novo;
        armazenamento.Salvar(cfg);
    }

    // Clique no título de uma coluna: 1º crescente, 2º decrescente, 3º volta à ordem original
    void ColunaClicada(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || !temResultados)
            return;

        var id = detalhes.Columns[e.ColumnIndex].Name;
        if (ordenarPor == id)
        {
            if (crescente)
                crescente = false;
            else
                ordenarPor = null;
        }
        else
        {
            ordenarPor = id;
            crescente = true;
        }
        MontarTabela();
    }
}
