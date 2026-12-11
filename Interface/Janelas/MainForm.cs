using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

partial class MainForm : Form
{

    const TextFormatFlags FlagsEsq = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

    const int CaixaX = 43;                       // caixa de seleção das notas, dentro da célula
    const int GrupoCaixaX = 4;                   // caixa "concluída" da pasta
    const int BotaoMoverX = 21;                  // botão de mover a pasta (ao lado direito da caixa)
    const int BotaoMoverLargura = 20;

    readonly ArmazenamentoConfig armazenamento = new();
    Config cfg;

    readonly BarraTitulo barraTitulo = new() { Titulo = "Soma XMLs" };
    readonly BotaoTitulo minBtn = new() { Glifo = GlifoTitulo.Minimizar };
    readonly BotaoTitulo maxBtn = new() { Glifo = GlifoTitulo.Maximizar };
    readonly BotaoTitulo fecharBtn = new() { Glifo = GlifoTitulo.Fechar };

    readonly Button adicionarBtn = NovoBotao("Adicionar pastas", Icones.PastaMais, 138);
    readonly Button xmlsBtn = NovoBotao("Adicionar XMLs", Icones.Documento, 122);
    readonly Button removerBtn = NovoBotao("Remover", Icones.XVermelho, 90);
    readonly Button limparBtn = NovoBotao("Limpar", Icones.Lixeira, 82);
    readonly Button somarBtn = NovoBotao("Somar", Icones.Calculadora, 90);
    readonly Button opcoesBtn = NovoBotao("Opções", Icones.Engrenagem, 88);
    readonly Button sobreBtn = NovoBotao("Sobre", Icones.Informacao, 80);

    readonly Panel grupoHost = new() { Dock = DockStyle.Top, Height = 146, Padding = new Padding(2, 4, 2, 6) };
    readonly DivisorClassico divisor = new();
    readonly GroupBox grupoPastas = new();
    readonly Panel listaPainel = new();
    readonly ListBox pastasLb = new()
    {
        SelectionMode = SelectionMode.MultiExtended,
        BorderStyle = BorderStyle.None,
        IntegralHeight = false,
        DrawMode = DrawMode.OwnerDrawFixed,
        ItemHeight = 20,
        BackColor = Color.White,
        Dock = DockStyle.Fill
    };
    readonly Label vazioPastasLbl = new();
    readonly DataGridView detalhes = new();
    readonly Label vazioLbl = new();
    readonly Panel statusPainel = new() { Dock = DockStyle.Bottom, Height = 24, Padding = new Padding(0, 2, 0, 0) };
    readonly CampoStatus campoStatus = new();
    readonly CampoStatus campoNotas = new();
    readonly CampoStatus campoTotal = new();
    readonly ToolTip dicaCaminho = new();
    readonly ToolTip dicaTabela = new();
    string dicaTabelaTexto = "";

    string? ultimaPasta;
    bool temResultados;
    bool montandoColunas;
    bool pesosAlterados;     // a largura de alguma coluna mudou e ainda não foi salva
    int guiaX = -1;          // posição da linha-guia enquanto se arrasta a borda de uma coluna (-1 = nenhuma)
    int dicaIndice = -2;
    Dictionary<string, bool>? abertasSalvas; // pastas abertas, guardadas durante uma nova leitura dos XMLs
    string? ordenarPor;      // id da coluna usada para ordenar (null = ordem original)
    bool crescente = true;
    readonly List<GrupoDetalhe> grupos = new();
    readonly List<string> idsColunas = new();   // ids das colunas, na ordem de criação
    List<PastaResultado> resultado = new();
    List<NotaXml> todasNotas = new();

    static Button NovoBotao(string texto, Bitmap? icone, int largura)
    {
        var b = new Button
        {
            Text = texto,
            Size = new Size(largura, 28),
            FlatStyle = FlatStyle.Standard,
            UseVisualStyleBackColor = true,
            TextAlign = ContentAlignment.MiddleCenter
        };
        if (icone != null)
        {
            b.Image = icone;
            b.ImageAlign = ContentAlignment.MiddleCenter;
            b.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        return b;
    }

    public MainForm()
    {
        cfg = armazenamento.Carregar();
        Cl.AplicarEsquema(cfg.EsquemaTitulo);
        Cl.DefinirFonte(cfg.TamanhoFonte);

        Text = "Soma XMLs";
        // Ícone da janela: o mesmo do .exe (somaxml98.ico); se não achar, usa o desenhado no código
        try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icones.CriarIcone(Icones.Calculadora); }
        catch { Icon = Icones.CriarIcone(Icones.Calculadora); }
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Cl.Face;
        ForeColor = Color.Black;
        Font = Cl.Fonte;
        Padding = new Padding(4);
        ClientSize = new Size(920, 620);
        MinimumSize = new Size(780, 460);
        DoubleBuffered = true;
        ResizeRedraw = true;
        AcceptButton = somarBtn;

        // ---------- Barra de título ----------
        barraTitulo.Dock = DockStyle.Top;
        barraTitulo.Height = 20;
        barraTitulo.Controls.Add(minBtn);
        barraTitulo.Controls.Add(maxBtn);
        barraTitulo.Controls.Add(fecharBtn);
        barraTitulo.Resize += (_, _) => PosicionarBotoesTitulo();
        barraTitulo.DoubleClick += (_, _) => AlternarMaximizar();
        minBtn.Click += (_, _) => WindowState = FormWindowState.Minimized;
        maxBtn.Click += (_, _) => AlternarMaximizar();
        fecharBtn.Click += (_, _) => Close();
        Activated += (_, _) => { barraTitulo.Ativa = true; barraTitulo.Invalidate(); };
        Deactivate += (_, _) => { barraTitulo.Ativa = false; barraTitulo.Invalidate(); };

        // ---------- Barra de ferramentas ----------
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 38 };
        adicionarBtn.Location = new Point(2, 5);
        xmlsBtn.Location = new Point(adicionarBtn.Right + 4, 5);
        removerBtn.Location = new Point(xmlsBtn.Right + 4, 5);
        limparBtn.Location = new Point(removerBtn.Right + 4, 5);
        var separador = new Label
        {
            BorderStyle = BorderStyle.Fixed3D,
            AutoSize = false,
            Width = 2,
            Height = 26,
            Location = new Point(limparBtn.Right + 8, 6)
        };
        somarBtn.Location = new Point(separador.Right + 8, 5);

        var direitaHost = new Panel { Dock = DockStyle.Right, Width = 182 };
        opcoesBtn.Location = new Point(2, 5);
        sobreBtn.Location = new Point(opcoesBtn.Right + 4, 5);
        direitaHost.Controls.Add(opcoesBtn);
        direitaHost.Controls.Add(sobreBtn);

        toolbar.Controls.Add(adicionarBtn);
        toolbar.Controls.Add(xmlsBtn);
        toolbar.Controls.Add(removerBtn);
        toolbar.Controls.Add(limparBtn);
        toolbar.Controls.Add(separador);
        toolbar.Controls.Add(somarBtn);
        toolbar.Controls.Add(direitaHost);
        toolbar.Paint += (_, e) =>
        {
            using var sombra = new Pen(Cl.Sombra);
            using var branco = new Pen(Color.White);
            e.Graphics.DrawLine(sombra, 0, toolbar.Height - 2, toolbar.Width, toolbar.Height - 2);
            e.Graphics.DrawLine(branco, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
        };

        // ---------- Pastas e arquivos (caixa de grupo + lista afundada) ----------
        grupoHost.Height = Math.Clamp(cfg.AlturaPastas, 80, 700);
        grupoPastas.Dock = DockStyle.Fill;
        grupoPastas.Text = "Pastas e arquivos";
        grupoPastas.Padding = new Padding(6, 2, 6, 6);

        listaPainel.Dock = DockStyle.Fill;
        listaPainel.BorderStyle = BorderStyle.Fixed3D;
        listaPainel.BackColor = Color.White;

        vazioPastasLbl.Dock = DockStyle.Fill;
        vazioPastasLbl.Text = "Arraste pastas ou arquivos XML do Explorador para cá\nou use os botões \"Adicionar pastas\" e \"Adicionar XMLs\".";
        vazioPastasLbl.TextAlign = ContentAlignment.MiddleCenter;
        vazioPastasLbl.ForeColor = Cl.Desabilitado;
        vazioPastasLbl.BackColor = Color.White;

        listaPainel.Controls.Add(vazioPastasLbl); // por cima da lista enquanto ela estiver vazia
        listaPainel.Controls.Add(pastasLb);
        grupoPastas.Controls.Add(listaPainel);
        grupoHost.Controls.Add(grupoPastas);

        // Divisor: arraste para dar mais (ou menos) espaço à lista de pastas
        divisor.SplitterMoved += (_, _) => { cfg.AlturaPastas = grupoHost.Height; armazenamento.Salvar(cfg); };

        // ---------- Resultados ----------
        var resultadosHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(2, 0, 2, 4) };
        var resultadosPainel = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.Fixed3D, BackColor = Color.White };

        EstilizarGrade(detalhes);
        AplicarEstiloGrade();
        detalhes.ShowCellToolTips = false; // as dicas da tabela são mostradas pelo próprio programa

        vazioLbl.Dock = DockStyle.Fill;
        vazioLbl.Text = "Os resultados aparecem aqui depois de somar.";
        vazioLbl.TextAlign = ContentAlignment.MiddleCenter;
        vazioLbl.ForeColor = Cl.Desabilitado;
        vazioLbl.BackColor = Color.White;

        resultadosPainel.Controls.Add(vazioLbl);
        resultadosPainel.Controls.Add(detalhes);
        resultadosHost.Controls.Add(resultadosPainel);

        // ---------- Barra de status ----------
        campoStatus.Dock = DockStyle.Fill;
        campoNotas.Dock = DockStyle.Right;
        campoNotas.Width = 150;
        campoTotal.Dock = DockStyle.Right;
        campoTotal.Width = 210;
        var canto = new CantoRedimensionar { Dock = DockStyle.Right, Width = 16 };
        statusPainel.Controls.Add(campoStatus); // preenche o resto
        statusPainel.Controls.Add(campoNotas);
        statusPainel.Controls.Add(campoTotal);
        statusPainel.Controls.Add(canto);       // o último adicionado fica na ponta direita
        statusPainel.Visible = cfg.MostrarBarraStatus;

        // A ordem importa: o controle que preenche vem primeiro; o último adicionado fica no topo.
        // O divisor fica logo abaixo da área das pastas e redimensiona essa área.
        Controls.Add(resultadosHost);
        Controls.Add(statusPainel);
        Controls.Add(divisor);
        Controls.Add(grupoHost);
        Controls.Add(toolbar);
        Controls.Add(barraTitulo);

        // ---------- Eventos ----------
        adicionarBtn.Click += AdicionarPastas;
        xmlsBtn.Click += AdicionarXmls;
        removerBtn.Click += (_, _) => RemoverSelecionadas();
        limparBtn.Click += (_, _) => { pastasLb.Items.Clear(); AtualizarPastas(); };
        somarBtn.Click += (_, _) => ExecutarSoma(false);
        opcoesBtn.Click += (_, _) => AbrirOpcoes();
        sobreBtn.Click += (_, _) => AbrirSobre();

        pastasLb.DrawItem += DesenharPasta;
        pastasLb.MouseMove += ListaMouseMove;
        pastasLb.SizeChanged += (_, _) => AjustarColunasLista();
        pastasLb.KeyDown += (_, e) => { if (e.KeyCode == Keys.Delete) RemoverSelecionadas(); };

        detalhes.CellMouseClick += DetalhesMouseClick;
        detalhes.CellMouseDoubleClick += DetalhesDuploClique;
        detalhes.ColumnHeaderMouseClick += ColunaClicada;
        detalhes.ColumnDisplayIndexChanged += ColunaReordenada;
        detalhes.MouseDown += TabelaMouseDown;
        detalhes.MouseMove += TabelaMouseMoveGuia;
        detalhes.MouseUp += TabelaMouseUp;
        detalhes.Paint += TabelaPaint;
        detalhes.CellPainting += DesenharColunaNome;
        detalhes.CellMouseMove += TabelaMouseMove;
        detalhes.CellMouseLeave += (_, _) => LimparDicaTabela();

        // Arrastar pastas ou XMLs do Explorador: vale para a lista e para as áreas vazias da janela
        foreach (var alvo in new Control[] { this, grupoPastas, listaPainel, pastasLb, vazioPastasLbl, resultadosPainel, detalhes, vazioLbl })
            HabilitarArrastar(alvo);

        AjustarColunasLista();
        AtualizarPastas();
        MostrarResultados();
        campoStatus.Text = "Pronto.";
    }

    // ---------- Janela sem moldura: borda, redimensionar, maximizar ----------

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Bevel.Elevado(e.Graphics, new Rectangle(0, 0, Width, Height));
    }

    // Permite redimensionar pelas bordas da janela (que não tem moldura do sistema)
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x84 && m.Result.ToInt32() == 1 && WindowState == FormWindowState.Normal) // WM_NCHITTEST / HTCLIENT
        {
            long lp = m.LParam.ToInt64();
            var p = PointToClient(new Point((short)(lp & 0xFFFF), (short)((lp >> 16) & 0xFFFF)));
            const int borda = 6;
            bool esq = p.X < borda;
            bool dir = p.X >= ClientSize.Width - borda;
            bool topo = p.Y < borda;
            bool baixo = p.Y >= ClientSize.Height - borda;

            if (topo && esq) m.Result = (IntPtr)13;        // HTTOPLEFT
            else if (topo && dir) m.Result = (IntPtr)14;   // HTTOPRIGHT
            else if (baixo && esq) m.Result = (IntPtr)16;  // HTBOTTOMLEFT
            else if (baixo && dir) m.Result = (IntPtr)17;  // HTBOTTOMRIGHT
            else if (esq) m.Result = (IntPtr)10;           // HTLEFT
            else if (dir) m.Result = (IntPtr)11;           // HTRIGHT
            else if (topo) m.Result = (IntPtr)12;          // HTTOP
            else if (baixo) m.Result = (IntPtr)15;         // HTBOTTOM
        }
    }

    void PosicionarBotoesTitulo()
    {
        int y = (barraTitulo.Height - 14) / 2;
        fecharBtn.Location = new Point(barraTitulo.Width - 2 - 16, y);
        maxBtn.Location = new Point(fecharBtn.Left - 2 - 16, y);
        minBtn.Location = new Point(maxBtn.Left - 16, y);
    }

    void AlternarMaximizar()
    {
        if (WindowState == FormWindowState.Maximized)
        {
            WindowState = FormWindowState.Normal;
        }
        else
        {
            MaximizedBounds = Screen.FromControl(this).WorkingArea; // não cobrir a barra de tarefas
            WindowState = FormWindowState.Maximized;
        }
        maxBtn.Glifo = WindowState == FormWindowState.Maximized ? GlifoTitulo.Restaurar : GlifoTitulo.Maximizar;
        maxBtn.Invalidate();
    }

    // ---------- Sobre e Opções ----------

    void AbrirSobre()
    {
        using var dlg = new SobreForm();
        dlg.ShowDialog(this);
    }

    void AbrirOpcoes()
    {
        using var dlg = new OpcoesForm(cfg);
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        var anterior = cfg;
        cfg = dlg.Resultado;
        AplicarConfig(anterior);
    }

    // Se uma coluna extra nova (ou com outro caminho) foi criada, é preciso ler os XMLs de novo
    static bool ExtrasMudaram(Config antes, Config depois)
    {
        var anterior = antes.Extras.ToDictionary(x => x.Id, x => x.Caminho + "|" + x.Numerica);
        foreach (var x in depois.Extras)
            if (!anterior.TryGetValue(x.Id, out var chave) || chave != x.Caminho + "|" + x.Numerica)
                return true;
        return false;
    }

    void AplicarConfig(Config anterior)
    {
        Cl.AplicarEsquema(cfg.EsquemaTitulo);
        Cl.DefinirFonte(cfg.TamanhoFonte);
        Font = Cl.Fonte;
        AplicarEstiloGrade();
        statusPainel.Visible = cfg.MostrarBarraStatus;
        AjustarColunasLista();

        if (temResultados)
        {
            if (ExtrasMudaram(anterior, cfg))
                ExecutarSoma(true);   // lê os XMLs de novo, mantendo as notas marcadas e desmarcadas
            else
                MontarTabela();
        }

        barraTitulo.Invalidate();
        pastasLb.Invalidate();
        detalhes.Invalidate();
        Invalidate(true);
        armazenamento.Salvar(cfg);
    }
}
