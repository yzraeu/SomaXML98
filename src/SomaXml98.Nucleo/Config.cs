using System.Text.Json;

namespace SomaXml98.Nucleo;

// Configurações do programa (os valores padrão são o estado original do software)
public class Config
{
    // Colunas
    public bool ColNotas { get; set; } = true;
    public bool ColEmissao { get; set; } = true;
    public bool ColCliente { get; set; } = true;
    public bool ColCidade { get; set; } = true;
    public bool ColValor { get; set; } = true;
    public List<ColunaXml> Extras { get; set; } = new();
    public List<string> OrdemColunas { get; set; } = new();   // vazio = ordem padrão

    // Aparência
    public string EsquemaTitulo { get; set; } = "Clássico (azul)";
    public float TamanhoFonte { get; set; } = 8.25f;
    public int AlturaLinha { get; set; } = 20;
    public bool LinhasAlternadas { get; set; } = true;
    public bool PastasEmNegrito { get; set; } = true;
    public bool MostrarBarraStatus { get; set; } = true;
    public int AlturaPastas { get; set; } = 146;              // altura da área das pastas (divisor)
    public int ColunasPastas { get; set; } = 1;               // lista de pastas e arquivos em 1, 2 ou 3 colunas
    public Dictionary<string, float> LarguraColunas { get; set; } = new(); // largura em pixels de cada coluna que o usuário ajustou (vazio = padrão)

    // Comportamento
    public bool ZeradasDesmarcadas { get; set; } = true;
    public bool PastasRecolhidas { get; set; } = true;
    public bool IncluirSubpastas { get; set; } = true;
    public string FormatoData { get; set; } = "dd/MM/yyyy";
    public bool FiltrarEmissor { get; set; }
    public string EmissorFiltro { get; set; } = "";
    public string PastaDestinoConcluidas { get; set; } = "";

    // Pastas marcadas como concluídas (caminhos)
    public List<string> PastasConcluidas { get; set; } = new();

    // Pastas que foram movidas pelo botão de mover: caminho atual -> caminho de origem
    public Dictionary<string, string> PastasMovidas { get; set; } = new();

    // Formato antigo (versões até 2.1.x): caminho -> origem. É convertido ao carregar.
    public Dictionary<string, string> Concluidas { get; set; } = new();

    public Config Clonar() =>
        JsonSerializer.Deserialize<Config>(JsonSerializer.Serialize(this)) ?? new Config();

    // ----- colunas: ordem, visibilidade e rótulos -----

    // Todas as colunas (menos "Pasta / nota", que é sempre a primeira), na ordem escolhida
    public List<string> IdsEmOrdem()
    {
        var padrao = new List<string> { "notas", "emissao", "cliente", "cidade" };
        padrao.AddRange(Extras.Select(e => "x:" + e.Id));
        padrao.Add("total");

        var ordem = OrdemColunas.Where(id => padrao.Contains(id)).Distinct().ToList();
        ordem.AddRange(padrao.Where(id => !ordem.Contains(id)));
        return ordem;
    }

    public bool EstaVisivel(string id)
    {
        switch (id)
        {
            case "notas": return ColNotas;
            case "emissao": return ColEmissao;
            case "cliente": return ColCliente;
            case "cidade": return ColCidade;
            case "total": return ColValor;
            default: return Extras.FirstOrDefault(e => "x:" + e.Id == id)?.Visivel ?? false;
        }
    }

    public void DefinirVisivel(string id, bool visivel)
    {
        switch (id)
        {
            case "notas": ColNotas = visivel; break;
            case "emissao": ColEmissao = visivel; break;
            case "cliente": ColCliente = visivel; break;
            case "cidade": ColCidade = visivel; break;
            case "total": ColValor = visivel; break;
            default:
                var extra = Extras.FirstOrDefault(e => "x:" + e.Id == id);
                if (extra != null)
                    extra.Visivel = visivel;
                break;
        }
    }

    public string RotuloColuna(string id)
    {
        switch (id)
        {
            case "notas": return "Notas (quantidade por pasta)";
            case "emissao": return "Emissão";
            case "cliente": return "Cliente destino";
            case "cidade": return "Cidade destino";
            case "total": return "Valor (R$)";
            default:
                var extra = Extras.FirstOrDefault(e => "x:" + e.Id == id);
                return extra == null ? id : extra.Titulo + "     [" + extra.Caminho + "]";
        }
    }

    // ----- pastas concluídas e pastas movidas -----

    static bool Igual(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    public void MigrarFormatoAntigo()
    {
        foreach (var par in Concluidas)
        {
            DefinirConcluida(par.Key, true);
            if (par.Value.Length > 0)
                MarcarMovida(par.Key, par.Value);
        }
        Concluidas.Clear();
    }

    public bool EstaConcluida(string pasta) => PastasConcluidas.Any(p => Igual(p, pasta));

    public void DefinirConcluida(string pasta, bool concluida)
    {
        PastasConcluidas.RemoveAll(p => Igual(p, pasta));
        if (concluida)
            PastasConcluidas.Add(pasta);
    }

    // Caminho de onde a pasta saiu ("" se ela não foi movida pelo botão)
    public string OrigemMovida(string pasta)
    {
        var chave = PastasMovidas.Keys.FirstOrDefault(k => Igual(k, pasta));
        return chave == null ? "" : PastasMovidas[chave];
    }

    public void MarcarMovida(string atual, string origem)
    {
        RemoverMovida(atual);
        PastasMovidas[atual] = origem;
    }

    public void RemoverMovida(string atual)
    {
        var chave = PastasMovidas.Keys.FirstOrDefault(k => Igual(k, atual));
        if (chave != null)
            PastasMovidas.Remove(chave);
    }

    // A pasta mudou de lugar: o estado dela (concluída / movida) acompanha o novo caminho
    public void RenomearCaminho(string antigo, string novo)
    {
        bool concluida = EstaConcluida(antigo);
        var origem = OrigemMovida(antigo);
        DefinirConcluida(antigo, false);
        RemoverMovida(antigo);
        if (concluida)
            DefinirConcluida(novo, true);
        if (origem.Length > 0)
            MarcarMovida(novo, origem);
    }
}
