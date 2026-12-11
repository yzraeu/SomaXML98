using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

partial class MainForm
{
    // "preservar": relê os XMLs mas mantém quais notas estavam marcadas ou desmarcadas
    void ExecutarSoma(bool preservar)
    {
        Dictionary<string, bool>? marcacao = preservar
            ? todasNotas.ToDictionary(n => n.Arquivo, n => n.Marcada, StringComparer.OrdinalIgnoreCase)
            : null;

        if (preservar)
        {
            abertasSalvas = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in grupos)
                abertasSalvas[g.Pasta] = g.Aberto;
        }

        LimparTabela();
        resultado = new List<PastaResultado>();
        todasNotas = new List<NotaXml>();
        temResultados = false;
        MostrarResultados();

        var itens = pastasLb.Items.Cast<string>().ToList();
        if (itens.Count == 0)
        {
            MessageBox.Show("Adicione pelo menos uma pasta ou arquivo XML para somar.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var soma = new ServicoSoma(cfg).Somar(itens, marcacao);
        resultado = soma.Pastas;
        todasNotas = soma.Notas;

        temResultados = true;
        MostrarResultados();
        MontarTabela();
        campoStatus.Text = soma.TemPastasAninhadas
            ? "Há pastas dentro de outras: no total geral, cada nota é contada uma vez."
            : "Clique em uma pasta para ver as notas e desmarque as que não devem entrar na soma.";

        if (soma.Erros.Count > 0)
            MessageBox.Show(
                $"{soma.Erros.Count} problema(s) encontrado(s):\n\n" + string.Join("\n", soma.Erros.Take(15)),
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
