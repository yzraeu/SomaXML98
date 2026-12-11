using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

partial class MainForm
{
    // ---------- Tabela: conteúdo ----------

    string TextoData(NotaXml n) =>
        n.Data?.ToString(cfg.FormatoData, CultureInfo.InvariantCulture) ?? n.EmissaoTexto;

    string TextoColuna(string id, NotaXml n)
    {
        switch (id)
        {
            case "doc": return "NF " + n.Numero;
            case "emissao": return TextoData(n);
            case "cliente": return n.Cliente;
            case "cidade": return n.Cidade;
            case "total": return n.Total.ToString("N2", Cultura.PtBr);
            default:
                return id.StartsWith("x:") && n.Extras.TryGetValue(id[2..], out var valor) ? valor : "";
        }
    }

    object[] LinhaDeNota(NotaXml nota) => idsColunas.Select(id => (object)TextoColuna(id, nota)).ToArray();

    object[] LinhaDeGrupo(string nome, string notas) =>
        idsColunas.Select(id => (object)(id == "doc" ? nome : id == "notas" ? notas : "")).ToArray();

    static DataGridViewRow NovaLinha(DataGridView grade, object[] valores)
    {
        var linha = new DataGridViewRow();
        linha.CreateCells(grade, valores);
        return linha;
    }

    void EstilizarCabecalhoGrupo(DataGridViewRow cab, int faixa, bool concluida)
    {
        // Linhas de pasta alternam entre dois tons de cinza (se a opção estiver ligada)
        cab.Height = cfg.AlturaLinha + 2;
        cab.DefaultCellStyle.BackColor = cfg.LinhasAlternadas && faixa % 2 == 1 ? Cl.FaixaB : Cl.FaixaA;
        cab.DefaultCellStyle.Font = FonteDoGrupo(concluida);
        // pasta concluída: tudo cinza e riscado (vazio = cor normal da coluna)
        cab.DefaultCellStyle.ForeColor = concluida ? Cl.Desabilitado : Color.Empty;
    }

    Font FonteDoGrupo(bool concluida)
    {
        if (concluida)
            return cfg.PastasEmNegrito ? Cl.FonteNegritoRiscada : Cl.FonteRiscada;
        return cfg.PastasEmNegrito ? Cl.FonteNegrito : Cl.Fonte;
    }

    // ----- ordenação -----

    static int CompararTexto(string a, string b) =>
        string.Compare(a, b, Cultura.PtBr, CompareOptions.IgnoreCase);

    static int CompararNumeroOuTexto(string a, string b) =>
        long.TryParse(a, out var na) && long.TryParse(b, out var nb) ? na.CompareTo(nb) : CompararTexto(a, b);

    int CompararNotas(NotaXml a, NotaXml b)
    {
        switch (ordenarPor)
        {
            case "doc": return CompararNumeroOuTexto(a.Numero, b.Numero);
            case "emissao": return Comparer<DateTime?>.Default.Compare(a.Data, b.Data);
            case "cliente": return CompararTexto(a.Cliente, b.Cliente);
            case "cidade": return CompararTexto(a.Cidade, b.Cidade);
            case "total": return a.Total.CompareTo(b.Total);
            default:
                if (ordenarPor != null && ordenarPor.StartsWith("x:"))
                {
                    var id = ordenarPor[2..];
                    a.Extras.TryGetValue(id, out var va);
                    b.Extras.TryGetValue(id, out var vb);
                    var coluna = cfg.Extras.FirstOrDefault(c => c.Id == id);
                    if (coluna?.Numerica == true &&
                        decimal.TryParse(va, NumberStyles.Number, Cultura.PtBr, out var da) &&
                        decimal.TryParse(vb, NumberStyles.Number, Cultura.PtBr, out var db))
                        return da.CompareTo(db);
                    return CompararTexto(va ?? "", vb ?? "");
                }
                return 0;
        }
    }

    // As notas de cada pasta são ordenadas pela coluna escolhida
    IEnumerable<NotaXml> OrdenarNotas(List<NotaXml> notas)
    {
        if (ordenarPor == null || ordenarPor == "notas")
            return notas;
        var comparador = Comparer<NotaXml>.Create(CompararNotas);
        return crescente ? notas.OrderBy(n => n, comparador) : notas.OrderByDescending(n => n, comparador);
    }

    string NomeDoGrupo(PastaResultado p) => p.Avulsos ? "XMLs avulsos" : Caminhos.NomeCurto(p.Pasta);

    // As pastas são ordenadas quando a coluna escolhida faz sentido para elas (nome, notas ou valor)
    IEnumerable<PastaResultado> OrdenarGrupos(List<PastaResultado> lista)
    {
        if (ordenarPor != "doc" && ordenarPor != "notas" && ordenarPor != "total")
            return lista;

        Func<PastaResultado, IComparable> chave = ordenarPor switch
        {
            "doc" => p => NomeDoGrupo(p),
            "notas" => p => p.Notas.Count(n => n.Marcada),
            _ => p => p.Notas.Where(n => n.Marcada).Sum(n => n.Total)
        };
        return crescente ? lista.OrderBy(chave) : lista.OrderByDescending(chave);
    }

    // Monta a tabela a partir dos dados já lidos (sem ler os XMLs de novo)
    void MontarTabela()
    {
        // lembra quais pastas estavam abertas
        var abertas = abertasSalvas ?? new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        abertasSalvas = null;
        foreach (var g in grupos)
            abertas[g.Pasta] = g.Aberto;

        LimparTabela();
        MontarColunas();

        // As linhas são montadas fora da tabela e adicionadas de uma vez (bem mais rápido)
        var linhas = new List<DataGridViewRow>();
        int faixa = 0;

        foreach (var pr in OrdenarGrupos(resultado))
        {
            var chave = pr.Avulsos ? ServicoSoma.ChaveAvulsos : pr.Pasta;
            var nomeGrupo = NomeDoGrupo(pr);
            bool concluida = cfg.EstaConcluida(chave);

            if (!pr.Existe)
            {
                var aviso = NovaLinha(detalhes, LinhaDeGrupo(nomeGrupo, "-"));
                aviso.Tag = new GrupoDetalhe { Nome = nomeGrupo + "  (não encontrado)", Pasta = chave, Avulsos = pr.Avulsos, Existe = false, Aberto = false, Concluida = concluida };
                EstilizarCabecalhoGrupo(aviso, faixa++, concluida);
                linhas.Add(aviso);
                continue;
            }

            bool aberto = abertas.TryGetValue(chave, out var anterior) ? anterior : !cfg.PastasRecolhidas;
            var grupo = new GrupoDetalhe
            {
                Nome = nomeGrupo,
                Pasta = chave,
                Avulsos = pr.Avulsos,
                Aberto = aberto,
                Concluida = concluida,
                Movida = !pr.Avulsos && cfg.OrigemMovida(pr.Pasta).Length > 0
            };
            var cab = NovaLinha(detalhes, LinhaDeGrupo(nomeGrupo, ""));
            cab.Tag = grupo;
            EstilizarCabecalhoGrupo(cab, faixa++, concluida);
            cab.Cells[0].ToolTipText = pr.Avulsos ? "Arquivos XML adicionados um a um" : pr.Pasta; // passe o mouse para ver o caminho completo
            grupo.Cabecalho = cab;
            grupos.Add(grupo);
            linhas.Add(cab);

            // Uma linha por nota (arquivo)
            foreach (var nota in OrdenarNotas(pr.Notas))
            {
                var linha = NovaLinha(detalhes, LinhaDeNota(nota));
                linha.Tag = nota;
                linha.Height = cfg.AlturaLinha;
                linha.Cells[0].ToolTipText = nota.Arquivo;
                linha.Visible = aberto;
                grupo.Linhas.Add(linha);
                linhas.Add(linha);
            }
        }

        detalhes.Rows.AddRange(linhas.ToArray());
        Recalcular();
        LimparSelecao(); // ao remontar, o DataGridView seleciona a 1ª linha sozinho: desfaz isso
    }

    // Quadradinho [+] / [-] da árvore, como no Explorer antigo
    static void DesenharCaixaArvore(Graphics g, Point p, bool aberto)
    {
        using var contorno = new Pen(Cl.Sombra);
        using var traco = new Pen(Color.Black);
        g.FillRectangle(Brushes.White, p.X, p.Y, 9, 9);
        g.DrawRectangle(contorno, p.X, p.Y, 8, 8);
        g.DrawLine(traco, p.X + 2, p.Y + 4, p.X + 6, p.Y + 4);
        if (!aberto)
            g.DrawLine(traco, p.X + 4, p.Y + 2, p.X + 4, p.Y + 6);
    }

    // Primeira coluna.
    // Pasta: [concluída] [+/-] ícone nome     Nota: [incluir na soma] ícone nome
    void DesenharColunaNome(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 0)
            return;
        if (e.Graphics is not Graphics g)
            return;

        var linha = detalhes.Rows[e.RowIndex];
        if (linha.Tag is not GrupoDetalhe && linha.Tag is not NotaXml)
            return;

        bool selecionada = (e.State & DataGridViewElementStates.Selected) != 0;
        e.PaintBackground(e.ClipBounds, selecionada);

        var r = e.CellBounds;
        int cy = r.Y + r.Height / 2;
        int x = r.X + 4;
        string texto;
        Font fonte;
        Color cor;

        if (linha.Tag is GrupoDetalhe grupo)
        {
            // [concluída] [mover] [+/-] [ícone] nome
            CheckBoxRenderer.DrawCheckBox(g, new Point(r.X + GrupoCaixaX, cy - 6),
                grupo.Concluida
                    ? System.Windows.Forms.VisualStyles.CheckBoxState.CheckedNormal
                    : System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal);
            if (grupo.PodeMover)
                DesenharBotaoMover(g, new Rectangle(r.X + BotaoMoverX, cy - 8, BotaoMoverLargura, 16), grupo.Movida);
            DesenharCaixaArvore(g, new Point(r.X + 46, cy - 4), grupo.Aberto);
            Icones.Desenhar(g, grupo.Avulsos ? Icones.Documento : Icones.Pasta, r.X + 62, cy - 8);
            x = r.X + 82;
            texto = grupo.Nome;
            fonte = FonteDoGrupo(grupo.Concluida);
            cor = selecionada ? Color.White : (grupo.Concluida ? Cl.Desabilitado : Color.Black);
        }
        else
        {
            var nota = (NotaXml)linha.Tag!;
            x = r.X + CaixaX;
            CheckBoxRenderer.DrawCheckBox(g, new Point(x, cy - 6),
                nota.Marcada
                    ? System.Windows.Forms.VisualStyles.CheckBoxState.CheckedNormal
                    : System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal);
            Icones.Desenhar(g, Icones.Documento, x + 19, cy - 8);
            x += 39;
            texto = "NF " + nota.Numero;
            fonte = detalhes.Font;
            cor = selecionada ? Color.White : (nota.Marcada ? Color.Black : Cl.Desabilitado);
        }

        TextRenderer.DrawText(g, texto, fonte,
            new Rectangle(x, r.Y, Math.Max(10, r.Right - x - 2), r.Height), cor, FlagsEsq);
        e.Handled = true;
    }

    // ----- cliques na tabela -----

    bool ClicouNaCaixa(DataGridViewRow linha, int x) => linha.Tag switch
    {
        GrupoDetalhe => x >= GrupoCaixaX - 2 && x <= GrupoCaixaX + 16,
        NotaXml => x >= CaixaX - 3 && x <= CaixaX + 16,
        _ => false
    };

    static bool ClicouNoBotaoMover(int x) => x >= BotaoMoverX && x <= BotaoMoverX + BotaoMoverLargura;

    void AlternarCaixa(DataGridViewRow linha)
    {
        if (linha.Tag is NotaXml nota)
        {
            nota.Marcada = !nota.Marcada;
            Recalcular();
        }
        else if (linha.Tag is GrupoDetalhe grupo)
        {
            AlternarConcluida(grupo);
        }
    }

    // Clique: caixa (nota inclusa na soma / pasta concluída) ou, na linha da pasta, recolher e expandir
    void DetalhesMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0 || e.Button != MouseButtons.Left)
            return;
        var linha = detalhes.Rows[e.RowIndex];

        if (e.ColumnIndex == 0 && ClicouNaCaixa(linha, e.X))
        {
            AlternarCaixa(linha);
            LimparSelecao();
            return;
        }

        // botão de mover (ao lado da caixa da pasta)
        if (e.ColumnIndex == 0 && linha.Tag is GrupoDetalhe movivel && movivel.PodeMover && ClicouNoBotaoMover(e.X))
        {
            MoverOuDevolver(movivel);
            LimparSelecao();
            return;
        }

        if (linha.Tag is GrupoDetalhe grupo)
        {
            detalhes.CurrentCell = null; // não dá para esconder a linha que está selecionada
            AplicarGrupo(linha, grupo, !grupo.Aberto);
        }
    }

    // O segundo clique de um clique duplo também vale como clique na caixa
    void DetalhesDuploClique(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 0 || e.Button != MouseButtons.Left)
            return;
        var linha = detalhes.Rows[e.RowIndex];
        if (ClicouNaCaixa(linha, e.X))
        {
            AlternarCaixa(linha);
            LimparSelecao();
        }
    }

    void AplicarGrupo(DataGridViewRow cabecalho, GrupoDetalhe grupo, bool aberto)
    {
        grupo.Aberto = aberto;
        foreach (var linha in grupo.Linhas)
            linha.Visible = aberto;
        detalhes.InvalidateRow(cabecalho.Index);
    }

    // ---------- Pasta concluída (e mover para outra pasta) ----------

    void Aviso(string texto) =>
        MessageBox.Show(texto, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    // Caixa da pasta: só marca ou desmarca como concluída (riscada e cinza). Não move nada.
    void AlternarConcluida(GrupoDetalhe grupo)
    {
        string chave = grupo.Avulsos ? ServicoSoma.ChaveAvulsos : grupo.Pasta;
        cfg.DefinirConcluida(chave, !grupo.Concluida);
        armazenamento.Salvar(cfg);
        MontarTabela();
    }

    // Botão ao lado da caixa: move a pasta para a pasta de destino; se ela já foi movida, devolve ao local de origem
    void MoverOuDevolver(GrupoDetalhe grupo)
    {
        if (!grupo.PodeMover)
            return;

        string atual = grupo.Pasta;
        string origem = cfg.OrigemMovida(atual);

        if (origem.Length > 0)
        {
            // já foi movida: devolve
            if (Directory.Exists(origem))
            {
                Aviso("Não foi possível devolver a pasta: já existe uma pasta em\n" + origem);
                return;
            }

            try
            {
                Arquivos.MoverDiretorio(atual, origem);
                AtualizarCaminhoPasta(atual, origem);
                cfg.RenomearCaminho(atual, origem);
                cfg.RemoverMovida(origem);
                campoStatus.Text = $"Pasta \"{grupo.Nome}\" devolvida ao local de origem.";
            }
            catch (Exception ex)
            {
                Aviso("Não foi possível devolver a pasta:\n" + ex.Message);
                return;
            }
        }
        else
        {
            // ainda no lugar original: move para a pasta de destino
            var destino = cfg.PastaDestinoConcluidas;
            if (destino.Length == 0 || !Directory.Exists(destino))
            {
                Aviso("Escolha primeiro a pasta de destino em Opções > Comportamento > Mover pastas.");
                return;
            }

            var novo = Path.Combine(destino, Caminhos.NomeCurto(atual));
            var dentroDela = atual.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            if (Directory.Exists(novo))
            {
                Aviso("Já existe uma pasta com esse nome no destino:\n" + novo);
                return;
            }
            if (novo.StartsWith(dentroDela, StringComparison.OrdinalIgnoreCase))
            {
                Aviso("A pasta de destino fica dentro da própria pasta que seria movida.");
                return;
            }

            try
            {
                Arquivos.MoverDiretorio(atual, novo);
                AtualizarCaminhoPasta(atual, novo);
                cfg.RenomearCaminho(atual, novo);
                cfg.MarcarMovida(novo, atual);
                campoStatus.Text = $"Pasta \"{grupo.Nome}\" movida para {destino}.";
            }
            catch (Exception ex)
            {
                Aviso("Não foi possível mover a pasta:\n" + ex.Message);
                return;
            }
        }

        armazenamento.Salvar(cfg);
        MontarTabela();
    }

    // Botãozinho 3D com uma seta: para a direita = mover; para a esquerda (apertado) = devolver
    static void DesenharBotaoMover(Graphics g, Rectangle r, bool devolver)
    {
        using var face = new SolidBrush(Cl.Face);
        using var seta = new SolidBrush(Color.FromArgb(0, 0, 128));
        g.FillRectangle(face, r);
        if (devolver)
            Bevel.Pressionado(g, r);
        else
            Bevel.Elevado(g, r);

        int d = devolver ? 1 : 0;
        int cx = r.X + r.Width / 2 + d;
        int cy = r.Y + r.Height / 2 + d;
        if (!devolver)
        {
            g.FillRectangle(seta, cx - 6, cy - 1, 7, 2);
            g.FillPolygon(seta, new[] { new Point(cx, cy - 4), new Point(cx + 5, cy), new Point(cx, cy + 4) });
        }
        else
        {
            g.FillRectangle(seta, cx - 1, cy - 1, 7, 2);
            g.FillPolygon(seta, new[] { new Point(cx, cy - 4), new Point(cx - 5, cy), new Point(cx, cy + 4) });
        }
    }

    // Dicas da tabela: os botões explicam o que fazem; o resto mostra o caminho completo
    void TabelaMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
    {
        string texto = "";
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            var linha = detalhes.Rows[e.RowIndex];
            if (e.ColumnIndex == 0 && linha.Tag is GrupoDetalhe grupo && ClicouNaCaixa(linha, e.X))
                texto = grupo.Concluida ? "Desmarcar como concluída" : "Marcar a pasta como concluída";
            else if (e.ColumnIndex == 0 && linha.Tag is GrupoDetalhe movivel && movivel.PodeMover && ClicouNoBotaoMover(e.X))
                texto = movivel.Movida ? "Devolver a pasta ao local de origem" : "Mover a pasta para a pasta de destino";
            else
                texto = linha.Cells[e.ColumnIndex].ToolTipText;
        }

        if (texto == dicaTabelaTexto)
            return;
        dicaTabelaTexto = texto;
        dicaTabela.SetToolTip(detalhes, texto);
    }

    void LimparDicaTabela()
    {
        dicaTabelaTexto = "";
        dicaTabela.SetToolTip(detalhes, "");
    }
}
