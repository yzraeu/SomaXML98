using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

// Um grupo (pasta) da lista de resultados, que pode ser recolhido
class GrupoDetalhe
{
    public string Nome { get; init; } = "";
    public string Pasta { get; set; } = "";         // muda se a pasta for movida
    public bool Avulsos { get; init; }
    public bool Existe { get; init; } = true;
    public bool Aberto { get; set; } = true;
    public bool Concluida { get; set; }
    public bool Movida { get; init; }               // a pasta foi movida pelo botão (pode ser devolvida)
    public bool PodeMover => !Avulsos && Existe;
    public DataGridViewRow? Cabecalho { get; set; }
    public List<DataGridViewRow> Linhas { get; } = new();
}
