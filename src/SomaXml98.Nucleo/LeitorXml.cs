using System.Xml.Linq;

namespace SomaXml98.Nucleo;

// Leitura de informações do XML por "caminho" (ex.: dest/enderDest/xMun)
public static class LeitorXml
{
    public static string LerCaminho(XDocument doc, string caminho)
    {
        var partes = caminho.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (partes.Length == 0)
            return "";

        XElement? atual = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == partes[0]);
        for (int i = 1; i < partes.Length && atual != null; i++)
        {
            var parte = partes[i];
            if (parte.StartsWith('@'))
                return atual.Attributes().FirstOrDefault(a => a.Name.LocalName == parte[1..])?.Value.Trim() ?? "";
            atual = atual.Elements().FirstOrDefault(x => x.Name.LocalName == parte);
        }
        return atual == null || atual.HasElements ? "" : atual.Value.Trim();
    }
}
