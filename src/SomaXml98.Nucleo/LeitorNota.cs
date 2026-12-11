using System.Globalization;
using System.Xml.Linq;

namespace SomaXml98.Nucleo;

// Lê uma NF-e de um arquivo XML
public sealed class LeitorNota
{
    readonly Config config;

    public LeitorNota(Config config) => this.config = config;

    // Devolve null se o arquivo não for uma NF-e ou não puder ser lido
    public NotaXml? Ler(string arquivo, ICollection<string> erros)
    {
        try
        {
            var doc = XDocument.Load(arquivo);

            // Dados de identificação da nota ficam dentro de <ide>
            var ide = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == "ide");
            var numero = LerTexto(ide, "nNF");
            if (numero.Length == 0)
                return null;

            var emissaoTexto = LerTexto(ide, "dhEmi");
            if (emissaoTexto.Length == 0)
                emissaoTexto = LerTexto(ide, "dEmi"); // NF-e versão 2.00
            DateTime? data = null;
            if (emissaoTexto.Length >= 10 &&
                DateTime.TryParseExact(emissaoTexto[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
                data = dia;

            // Destinatário e emitente da nota
            var cliente = LeitorXml.LerCaminho(doc, "dest/xNome");
            var cidade = LeitorXml.LerCaminho(doc, "dest/enderDest/xMun");
            var emitCnpj = LeitorXml.LerCaminho(doc, "emit/CNPJ");
            var emitNome = LeitorXml.LerCaminho(doc, "emit/xNome");
            var emitFantasia = LeitorXml.LerCaminho(doc, "emit/xFant");

            // Colunas extras escolhidas nas Opções
            var extras = new Dictionary<string, string>();
            foreach (var coluna in config.Extras)
            {
                var bruto = LeitorXml.LerCaminho(doc, coluna.Caminho);
                if (coluna.Numerica && decimal.TryParse(bruto, NumberStyles.Number, CultureInfo.InvariantCulture, out var numero2))
                    bruto = numero2.ToString("N2", Cultura.PtBr);
                extras[coluna.Id] = bruto;
            }

            // Uma nota pode ter mais de uma forma de pagamento (várias <vPag>)
            var valores = doc.Descendants()
                .Where(x => x.Name.LocalName == "vPag")
                .Select(x => decimal.Parse(x.Value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture))
                .ToList();

            // A nota começa desmarcada se for de R$ 0,00 ou de um emitente diferente do filtro (conforme as Opções)
            bool zerada = config.ZeradasDesmarcadas && valores.Sum() == 0m;
            bool outroEmissor = config.FiltrarEmissor && !FiltroEmissor.Confere(config.EmissorFiltro, emitCnpj, emitNome, emitFantasia);

            return new NotaXml
            {
                Arquivo = arquivo,
                Numero = numero,
                Data = data,
                EmissaoTexto = emissaoTexto,
                Cliente = cliente,
                Cidade = cidade,
                EmitCnpj = emitCnpj,
                EmitNome = emitNome,
                EmitFantasia = emitFantasia,
                Extras = extras,
                Valores = valores,
                Marcada = !zerada && !outroEmissor
            };
        }
        catch (Exception ex)
        {
            erros.Add($"{Path.GetFileName(arquivo)}: {ex.Message}");
            return null;
        }
    }

    static string LerTexto(XElement? pai, string nome) =>
        pai?.Elements().FirstOrDefault(x => x.Name.LocalName == nome)?.Value.Trim() ?? "";
}
