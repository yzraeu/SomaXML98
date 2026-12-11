using System.Globalization;
using System.Text;

namespace SomaXml98.Nucleo;

// Filtro por emitente da nota (tag <emit>: CNPJ, xNome ou xFant)
public static class FiltroEmissor
{
    static string Normalizar(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in decomposto)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(ch));
        return sb.ToString().Trim();
    }

    static string Digitos(string texto) => new(texto.Where(char.IsDigit).ToArray());

    // "filtro": um ou mais termos separados por ponto e vírgula (nome, fantasia ou CNPJ)
    public static bool Confere(string filtro, string cnpj, string nome, string fantasia)
    {
        var termos = filtro.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (termos.Length == 0)
            return true; // campo vazio: não filtra nada

        var nomeN = Normalizar(nome);
        var fantasiaN = Normalizar(fantasia);
        var cnpjD = Digitos(cnpj);

        foreach (var termo in termos)
        {
            bool numerico = termo.All(ch => char.IsDigit(ch) || ch is '.' or '-' or '/' or ' ');
            if (numerico)
            {
                var d = Digitos(termo);
                if (d.Length >= 4 && cnpjD.Contains(d))
                    return true;
                continue;
            }

            var t = Normalizar(termo);
            if (t.Length > 0 && (nomeN.Contains(t) || fantasiaN.Contains(t)))
                return true;
        }
        return false;
    }
}
