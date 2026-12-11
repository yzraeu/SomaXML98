namespace SomaXml98.Nucleo;

// Resultado de uma leitura completa: pastas, notas (sem repetição) e problemas encontrados
public sealed class ResultadoSoma
{
    public List<PastaResultado> Pastas { get; } = new();
    public List<NotaXml> Notas { get; } = new();
    public List<string> Erros { get; } = new();
    public bool TemPastasAninhadas { get; init; }
}

// Lê os XMLs das pastas e arquivos escolhidos e agrupa as notas
public sealed class ServicoSoma
{
    public const string ChaveAvulsos = "<xmls-avulsos>"; // identifica o grupo dos XMLs avulsos

    readonly Config config;

    public ServicoSoma(Config config) => this.config = config;

    // "marcacao": quais arquivos estavam marcados antes de reler (preserva a escolha do usuário)
    public ResultadoSoma Somar(IEnumerable<string> itens, IReadOnlyDictionary<string, bool>? marcacao = null)
    {
        var lista = itens.ToList();
        var erros = new List<string>();
        var pastas = new List<PastaResultado>();
        var leitor = new LeitorNota(config);

        // Cada XML é lido uma única vez, mesmo que apareça em mais de uma pasta selecionada
        var cache = new Dictionary<string, NotaXml?>(StringComparer.OrdinalIgnoreCase);

        NotaXml? Obter(string arquivo, bool avulso)
        {
            if (!cache.TryGetValue(arquivo, out var nota))
            {
                nota = leitor.Ler(arquivo, erros);
                if (nota == null && avulso)
                    erros.Add($"{Path.GetFileName(arquivo)}: não parece ser uma NF-e (número da nota não encontrado).");
                if (nota != null && marcacao != null && marcacao.TryGetValue(arquivo, out var marcada))
                    nota.Marcada = marcada;
                cache[arquivo] = nota;
            }
            return nota;
        }

        var opcoes = new EnumerationOptions { RecurseSubdirectories = config.IncluirSubpastas, IgnoreInaccessible = true };
        PastaResultado? avulsos = null; // todos os XMLs avulsos formam um único grupo

        foreach (var item in lista)
        {
            if (Caminhos.EhArquivo(item))
            {
                if (avulsos == null)
                {
                    avulsos = new PastaResultado { Pasta = ChaveAvulsos, Avulsos = true, Existe = true };
                    pastas.Add(avulsos);
                }

                if (!File.Exists(item))
                {
                    erros.Add($"Arquivo não encontrado: {item}");
                    continue;
                }

                var avulsa = Obter(item, true);
                if (avulsa != null && !avulsos.Notas.Contains(avulsa))
                    avulsos.Notas.Add(avulsa);
                continue;
            }

            var pr = new PastaResultado { Pasta = item, Existe = Directory.Exists(item) };
            pastas.Add(pr);

            if (!pr.Existe)
            {
                erros.Add($"Pasta não encontrada: {item}");
                continue;
            }

            foreach (var arquivo in Directory.EnumerateFiles(item, "*.xml", opcoes))
            {
                var nota = Obter(arquivo, false);
                if (nota != null)
                    pr.Notas.Add(nota);
            }
        }

        var resultado = new ResultadoSoma
        {
            TemPastasAninhadas = Caminhos.TemPastaDentroDeOutra(lista.Where(i => !Caminhos.EhArquivo(i)))
        };
        resultado.Pastas.AddRange(pastas);
        resultado.Notas.AddRange(cache.Values.Where(n => n != null).Cast<NotaXml>());
        resultado.Erros.AddRange(erros);
        return resultado;
    }
}
