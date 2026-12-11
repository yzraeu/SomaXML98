using System.IO;
using System.Drawing;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

// Tela "Opções": colunas, tags do XML, aparência e comportamento
class OpcoesForm : JanelaClassica
{
    static readonly (string Texto, float Valor)[] Fontes =
    {
        ("Pequena (8)", 8f), ("Padrão (8,25)", 8.25f), ("Média (9)", 9f), ("Grande (10)", 10f)
    };

    static readonly (string Texto, int Valor)[] Alturas =
    {
        ("Compacta (20)", 20), ("Média (24)", 24), ("Grande (28)", 28)
    };

    static readonly (string Texto, string Formato)[] Datas =
    {
        ("15/03/2024   (dd/mm/aaaa)", "dd/MM/yyyy"),
        ("15/03/24   (dd/mm/aa)", "dd/MM/yy"),
        ("2024-03-15   (aaaa-mm-dd)", "yyyy-MM-dd"),
        ("15-03-2024   (dd-mm-aaaa)", "dd-MM-yyyy")
    };

    public Config Resultado { get; private set; }

    Config cfg;
    List<ColunaXml> sugestoesDisponiveis = new();
    List<string> idsLista = new();

    readonly CheckedListBox colunasLista = new() { CheckOnClick = true, IntegralHeight = false };
    readonly ComboBox sugestoesCb = NovoCombo(12, 40, 300);
    readonly TextBox tituloTb = new() { Location = new Point(12, 114), Size = new Size(160, 21) };
    readonly TextBox caminhoTb = new() { Location = new Point(182, 114), Size = new Size(236, 21) };
    readonly ComboBox esquemaCb = NovoCombo(10, 32, 260);
    readonly ComboBox fonteCb = NovoCombo(10, 84, 260);
    readonly ComboBox alturaCb = NovoCombo(10, 136, 260);
    readonly ComboBox dataCb = NovoCombo(10, 100, 280);
    readonly ComboBox colunasPastasCb = NovoCombo(10, 188, 260);
    readonly CheckBox alternadasCk = NovoCheck("Alternar a cor das linhas de pasta", 10, 232);
    readonly CheckBox negritoCk = NovoCheck("Mostrar os nomes das pastas em negrito", 10, 258);
    readonly CheckBox statusCk = NovoCheck("Mostrar a barra de status", 10, 284);
    readonly CheckBox zeradasCk = NovoCheck("Notas de R$ 0,00 começam desmarcadas", 10, 10);
    readonly CheckBox recolhidasCk = NovoCheck("Pastas começam recolhidas (fechadas)", 10, 32);
    readonly CheckBox subpastasCk = NovoCheck("Procurar os XMLs também nas subpastas", 10, 54);
    readonly CheckBox emissorCk = NovoCheck("Só deixar marcadas as notas emitidas por:", 12, 18);
    readonly TextBox emissorTb = new() { Location = new Point(12, 42), Size = new Size(404, 21) };
    readonly TextBox destinoTb = new() { Location = new Point(12, 42), Size = new Size(312, 21) };

    static ComboBox NovoCombo(int x, int y, int largura) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Location = new Point(x, y),
        Size = new Size(largura, 21)
    };

    static CheckBox NovoCheck(string texto, int x, int y) => new()
    {
        Text = texto,
        Location = new Point(x, y),
        Size = new Size(410, 20),
        FlatStyle = FlatStyle.Standard
    };

    static Label NovoRotulo(string texto, int x, int y, int largura = 430, int altura = 16) => new()
    {
        Text = texto,
        AutoSize = false,
        Location = new Point(x, y),
        Size = new Size(largura, altura)
    };

    static Button NovoBotao(string texto, int x, int y, int largura, int altura = 26) => new()
    {
        Text = texto,
        Location = new Point(x, y),
        Size = new Size(largura, altura),
        FlatStyle = FlatStyle.Standard
    };

    public OpcoesForm(Config atual) : base("Opções")
    {
        cfg = atual.Clonar();
        Resultado = cfg;
        ClientSize = new Size(486, 510);

        var abas = new AbasClassicas { Location = new Point(6, 6), Size = new Size(466, 430) };

        // ----- Aba 1: colunas e tags do XML -----
        var paginaColunas = abas.AdicionarAba("Colunas");
        paginaColunas.Controls.Add(NovoRotulo("Marque as colunas que você quer ver. A ordem da lista é a ordem na tabela (a coluna \"Pasta / nota\" sempre aparece primeiro):", 10, 8, 430, 32));
        colunasLista.Location = new Point(10, 44);
        colunasLista.Size = new Size(340, 130);
        paginaColunas.Controls.Add(colunasLista);

        var subirBtn = NovoBotao("Subir", 358, 44, 82, 24);
        var descerBtn = NovoBotao("Descer", 358, 72, 82, 24);
        subirBtn.Click += (_, _) => MoverColuna(-1);
        descerBtn.Click += (_, _) => MoverColuna(1);
        paginaColunas.Controls.Add(subirBtn);
        paginaColunas.Controls.Add(descerBtn);

        var removerExtraBtn = NovoBotao("Remover coluna extra selecionada", 10, 178, 230, 24);
        removerExtraBtn.Click += (_, _) => RemoverExtra();
        paginaColunas.Controls.Add(removerExtraBtn);
        var dica = NovoRotulo("Dica: você também pode arrastar os títulos das colunas na própria tabela.", 250, 176, 190, 30);
        dica.ForeColor = Cl.Desabilitado;
        paginaColunas.Controls.Add(dica);

        var grupoTags = new GroupBox { Text = "Adicionar informação do XML como coluna", Location = new Point(10, 212), Size = new Size(430, 176) };
        grupoTags.Controls.Add(NovoRotulo("Sugestões de tags prontas:", 12, 22, 300));
        grupoTags.Controls.Add(sugestoesCb);
        var adicionarSugBtn = NovoBotao("Adicionar", 320, 38, 98, 24);
        adicionarSugBtn.Click += (_, _) => AdicionarSugestao();
        grupoTags.Controls.Add(adicionarSugBtn);

        grupoTags.Controls.Add(NovoRotulo("Ou crie a sua própria coluna:", 12, 76, 300));
        grupoTags.Controls.Add(NovoRotulo("Título da coluna", 12, 96, 160));
        grupoTags.Controls.Add(tituloTb);
        grupoTags.Controls.Add(NovoRotulo("Tag ou caminho no XML", 182, 96, 236));
        grupoTags.Controls.Add(caminhoTb);
        var exemplos = NovoRotulo("Exemplos:   vFrete     dest/CNPJ     infNFe/@Id", 12, 142, 300);
        exemplos.ForeColor = Cl.Desabilitado;
        grupoTags.Controls.Add(exemplos);
        var adicionarPersBtn = NovoBotao("Adicionar", 320, 142, 98, 24);
        adicionarPersBtn.Click += (_, _) => AdicionarPersonalizada();
        grupoTags.Controls.Add(adicionarPersBtn);
        paginaColunas.Controls.Add(grupoTags);

        // ----- Aba 2: aparência -----
        var paginaAparencia = abas.AdicionarAba("Aparência");
        paginaAparencia.Controls.Add(NovoRotulo("Esquema de cores (barra de título e seleção):", 10, 14));
        paginaAparencia.Controls.Add(esquemaCb);
        paginaAparencia.Controls.Add(NovoRotulo("Tamanho da letra:", 10, 66));
        paginaAparencia.Controls.Add(fonteCb);
        paginaAparencia.Controls.Add(NovoRotulo("Altura das linhas da tabela:", 10, 118));
        paginaAparencia.Controls.Add(alturaCb);
        paginaAparencia.Controls.Add(NovoRotulo("Colunas na lista de pastas e arquivos:", 10, 170));
        paginaAparencia.Controls.Add(colunasPastasCb);
        paginaAparencia.Controls.Add(alternadasCk);
        paginaAparencia.Controls.Add(negritoCk);
        paginaAparencia.Controls.Add(statusCk);

        // ----- Aba 3: comportamento -----
        var paginaComportamento = abas.AdicionarAba("Comportamento");
        paginaComportamento.Controls.Add(zeradasCk);
        paginaComportamento.Controls.Add(recolhidasCk);
        paginaComportamento.Controls.Add(subpastasCk);
        paginaComportamento.Controls.Add(NovoRotulo("Formato da data de emissão:", 10, 82));
        paginaComportamento.Controls.Add(dataCb);

        var grupoEmissor = new GroupBox { Text = "Emissor das notas", Location = new Point(10, 134), Size = new Size(430, 88) };
        grupoEmissor.Controls.Add(emissorCk);
        grupoEmissor.Controls.Add(emissorTb);
        var ajudaEmissor = NovoRotulo("Nome (xNome), nome fantasia (xFant) ou CNPJ do emitente. Use ; para vários.", 12, 68, 408, 14);
        ajudaEmissor.ForeColor = Cl.Desabilitado;
        grupoEmissor.Controls.Add(ajudaEmissor);
        paginaComportamento.Controls.Add(grupoEmissor);

        var grupoConcluida = new GroupBox { Text = "Mover pastas", Location = new Point(10, 230), Size = new Size(430, 88) };
        grupoConcluida.Controls.Add(NovoRotulo("Pasta de destino do botão com a seta (ao lado da caixa de cada pasta):", 12, 20, 408, 16));
        grupoConcluida.Controls.Add(destinoTb);
        var procurarBtn = NovoBotao("Procurar...", 330, 40, 88, 24);
        procurarBtn.Click += (_, _) => EscolherDestino();
        grupoConcluida.Controls.Add(procurarBtn);
        var ajudaConcluida = NovoRotulo("Clique de novo no botão para devolver a pasta ao local de onde ela saiu.", 12, 68, 408, 14);
        ajudaConcluida.ForeColor = Cl.Desabilitado;
        grupoConcluida.Controls.Add(ajudaConcluida);
        paginaComportamento.Controls.Add(grupoConcluida);

        paginaComportamento.Controls.Add(NovoRotulo(
            "Colunas e aparência mudam na hora. As demais opções valem na próxima vez que você clicar em Somar.",
            10, 330, 430, 32));

        // Listas de escolha
        esquemaCb.Items.AddRange(Cl.Esquemas.Select(x => (object)x.Nome).ToArray());
        fonteCb.Items.AddRange(Fontes.Select(x => (object)x.Texto).ToArray());
        alturaCb.Items.AddRange(Alturas.Select(x => (object)x.Texto).ToArray());
        dataCb.Items.AddRange(Datas.Select(x => (object)x.Texto).ToArray());
        colunasPastasCb.Items.AddRange(new object[] { "1 coluna", "2 colunas", "3 colunas" });

        // ----- Botões -----
        var padraoBtn = NovoBotao("Restaurar padrão", 6, 446, 124);
        var okBtn = NovoBotao("OK", 300, 446, 84);
        var cancelarBtn = NovoBotao("Cancelar", 390, 446, 84);
        padraoBtn.Click += (_, _) => RestaurarPadrao();
        okBtn.Click += (_, _) => Confirmar();
        cancelarBtn.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = okBtn;

        Conteudo.Controls.Add(abas);
        Conteudo.Controls.Add(padraoBtn);
        Conteudo.Controls.Add(okBtn);
        Conteudo.Controls.Add(cancelarBtn);

        PreencherControles();
    }

    // ---------- colunas ----------

    void AtualizarListaColunas(string? selecionar = null)
    {
        idsLista = cfg.IdsEmOrdem();
        colunasLista.Items.Clear();
        foreach (var id in idsLista)
            colunasLista.Items.Add(cfg.RotuloColuna(id), cfg.EstaVisivel(id));

        if (selecionar != null)
        {
            int i = idsLista.IndexOf(selecionar);
            if (i >= 0)
                colunasLista.SelectedIndex = i;
        }
    }

    // Guarda no cfg o que está marcado na lista (antes de recriar a lista ou fechar)
    void SincronizarChecks()
    {
        for (int i = 0; i < idsLista.Count && i < colunasLista.Items.Count; i++)
            cfg.DefinirVisivel(idsLista[i], colunasLista.GetItemChecked(i));
    }

    void MoverColuna(int delta)
    {
        int i = colunasLista.SelectedIndex;
        int j = i + delta;
        if (i < 0 || j < 0 || j >= idsLista.Count)
            return;

        SincronizarChecks();
        var ids = cfg.IdsEmOrdem();
        (ids[i], ids[j]) = (ids[j], ids[i]);
        cfg.OrdemColunas = ids;
        AtualizarListaColunas(ids[j]);
    }

    void AtualizarSugestoes()
    {
        sugestoesDisponiveis = Sugestoes.Todas.Where(s => !cfg.Extras.Any(x => x.Id == s.Id)).ToList();
        sugestoesCb.Items.Clear();
        sugestoesCb.Items.AddRange(sugestoesDisponiveis.Select(s => (object)(s.Titulo + "   [" + s.Caminho + "]")).ToArray());
        if (sugestoesCb.Items.Count > 0)
            sugestoesCb.SelectedIndex = 0;
    }

    void AdicionarSugestao()
    {
        int i = sugestoesCb.SelectedIndex;
        if (i < 0 || i >= sugestoesDisponiveis.Count)
            return;

        var s = sugestoesDisponiveis[i];
        SincronizarChecks();
        cfg.Extras.Add(new ColunaXml { Id = s.Id, Titulo = s.Titulo, Caminho = s.Caminho, Numerica = s.Numerica, Visivel = true });
        AtualizarListaColunas("x:" + s.Id);
        AtualizarSugestoes();
    }

    void AdicionarPersonalizada()
    {
        var titulo = tituloTb.Text.Trim();
        var caminho = caminhoTb.Text.Trim();
        if (titulo.Length == 0 || caminho.Length == 0)
        {
            MessageBox.Show("Preencha o título da coluna e a tag (ou caminho) do XML.",
                "Opções", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SincronizarChecks();
        var id = "x" + Guid.NewGuid().ToString("N")[..8];
        cfg.Extras.Add(new ColunaXml { Id = id, Titulo = titulo, Caminho = caminho, Visivel = true });
        tituloTb.Clear();
        caminhoTb.Clear();
        AtualizarListaColunas("x:" + id);
        AtualizarSugestoes();
    }

    void RemoverExtra()
    {
        int i = colunasLista.SelectedIndex;
        if (i < 0 || i >= idsLista.Count || !idsLista[i].StartsWith("x:"))
        {
            MessageBox.Show("Selecione uma coluna extra na lista. As colunas padrão podem ser apenas ocultadas (desmarcadas).",
                "Opções", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SincronizarChecks();
        var id = idsLista[i][2..];
        cfg.Extras.RemoveAll(x => x.Id == id);
        cfg.OrdemColunas.Remove("x:" + id);
        AtualizarListaColunas();
        AtualizarSugestoes();
    }

    void EscolherDestino()
    {
        var dlg = new Microsoft.Win32.OpenFolderDialog { Title = "Escolha a pasta de destino das pastas concluídas" };
        if (Directory.Exists(destinoTb.Text))
            dlg.InitialDirectory = destinoTb.Text;
        if (dlg.ShowDialog() == true)
            destinoTb.Text = dlg.FolderName;
    }

    // ---------- preencher / confirmar ----------

    void RestaurarPadrao()
    {
        // mantém o que não é "opção": pastas concluídas, pastas movidas e altura do divisor
        var concluidas = cfg.PastasConcluidas;
        var movidas = cfg.PastasMovidas;
        var altura = cfg.AlturaPastas;
        cfg = new Config { PastasConcluidas = concluidas, PastasMovidas = movidas, AlturaPastas = altura };
        Resultado = cfg;
        PreencherControles();
    }

    void PreencherControles()
    {
        AtualizarListaColunas();
        AtualizarSugestoes();

        int e = Array.FindIndex(Cl.Esquemas, x => x.Nome == cfg.EsquemaTitulo);
        esquemaCb.SelectedIndex = e < 0 ? 0 : e;

        int f = Array.FindIndex(Fontes, x => Math.Abs(x.Valor - cfg.TamanhoFonte) < 0.01f);
        fonteCb.SelectedIndex = f < 0 ? 1 : f;

        int a = Array.FindIndex(Alturas, x => x.Valor == cfg.AlturaLinha);
        alturaCb.SelectedIndex = a < 0 ? 0 : a;

        int d = Array.FindIndex(Datas, x => x.Formato == cfg.FormatoData);
        dataCb.SelectedIndex = d < 0 ? 0 : d;

        alternadasCk.Checked = cfg.LinhasAlternadas;
        negritoCk.Checked = cfg.PastasEmNegrito;
        statusCk.Checked = cfg.MostrarBarraStatus;
        colunasPastasCb.SelectedIndex = Math.Clamp(cfg.ColunasPastas, 1, 3) - 1;
        zeradasCk.Checked = cfg.ZeradasDesmarcadas;
        recolhidasCk.Checked = cfg.PastasRecolhidas;
        subpastasCk.Checked = cfg.IncluirSubpastas;
        emissorCk.Checked = cfg.FiltrarEmissor;
        emissorTb.Text = cfg.EmissorFiltro;
        destinoTb.Text = cfg.PastaDestinoConcluidas;
    }

    void Confirmar()
    {
        if (emissorCk.Checked && emissorTb.Text.Trim().Length == 0)
        {
            MessageBox.Show("Digite o nome ou o CNPJ do emissor, ou desmarque a opção de filtrar por emissor.",
                "Opções", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var destino = destinoTb.Text.Trim();
        if (destino.Length > 0 && !Directory.Exists(destino))
        {
            MessageBox.Show("A pasta de destino não existe. Escolha outra com o botão Procurar, ou deixe o campo vazio.",
                "Opções", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SincronizarChecks();
        cfg.EsquemaTitulo = Cl.Esquemas[Math.Max(0, esquemaCb.SelectedIndex)].Nome;
        cfg.TamanhoFonte = Fontes[Math.Max(0, fonteCb.SelectedIndex)].Valor;
        cfg.AlturaLinha = Alturas[Math.Max(0, alturaCb.SelectedIndex)].Valor;
        cfg.FormatoData = Datas[Math.Max(0, dataCb.SelectedIndex)].Formato;
        cfg.LinhasAlternadas = alternadasCk.Checked;
        cfg.PastasEmNegrito = negritoCk.Checked;
        cfg.MostrarBarraStatus = statusCk.Checked;
        cfg.ColunasPastas = Math.Max(0, colunasPastasCb.SelectedIndex) + 1;
        cfg.ZeradasDesmarcadas = zeradasCk.Checked;
        cfg.PastasRecolhidas = recolhidasCk.Checked;
        cfg.IncluirSubpastas = subpastasCk.Checked;
        cfg.FiltrarEmissor = emissorCk.Checked;
        cfg.EmissorFiltro = emissorTb.Text.Trim();
        cfg.PastaDestinoConcluidas = destinoTb.Text.Trim();

        Resultado = cfg;
        DialogResult = DialogResult.OK;
        Close();
    }
}
