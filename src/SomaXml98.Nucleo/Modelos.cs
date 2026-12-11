namespace SomaXml98.Nucleo;

public class NotaXml
{
    public string Arquivo { get; set; } = "";       // muda se a pasta for movida
    public string Numero { get; init; } = "";
    public DateTime? Data { get; init; }
    public string EmissaoTexto { get; init; } = "";
    public string Cliente { get; init; } = "";
    public string Cidade { get; init; } = "";
    public string EmitCnpj { get; init; } = "";
    public string EmitNome { get; init; } = "";
    public string EmitFantasia { get; init; } = "";
    public Dictionary<string, string> Extras { get; init; } = new();
    public List<decimal> Valores { get; init; } = new();
    public bool Marcada { get; set; } = true;       // entra na soma?
    public decimal Total => Valores.Sum();          // soma dos pagamentos da nota
}

public class PastaResultado
{
    public string Pasta { get; set; } = "";         // muda se a pasta for movida
    public bool Avulsos { get; init; }              // grupo dos XMLs adicionados um a um
    public bool Existe { get; init; }
    public List<NotaXml> Notas { get; } = new();
}


// Coluna extra: uma informação do XML (tag ou caminho) mostrada como coluna
public class ColunaXml
{
    public string Id { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Caminho { get; set; } = "";   // ex.: "vFrete", "dest/CNPJ", "infNFe/@Id"
    public bool Numerica { get; set; }
    public bool Visivel { get; set; } = true;
}
