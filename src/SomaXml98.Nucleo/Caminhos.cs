namespace SomaXml98.Nucleo;

// Operações de caminho usadas pela soma e pela interface
public static class Caminhos
{
    // Um item que termina em .xml é um arquivo avulso; qualquer outro é uma pasta
    public static bool EhArquivo(string caminho) => caminho.EndsWith(".xml", StringComparison.OrdinalIgnoreCase);

    public static string NomeCurto(string pasta)
    {
        var nome = Path.GetFileName(pasta.TrimEnd('\\', '/'));
        return string.IsNullOrEmpty(nome) ? pasta : nome;
    }

    public static bool TemPastaDentroDeOutra(IEnumerable<string> pastas)
    {
        var lista = pastas.ToList();
        foreach (var a in lista)
            foreach (var b in lista)
            {
                if (ReferenceEquals(a, b)) continue;
                var baseA = a.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
                if (b.StartsWith(baseA, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        return false;
    }

    // A pasta "antigo" mudou para "novo": acompanha o prefixo do caminho
    public static string SubstituirPrefixo(string caminho, string antigo, string novo)
    {
        if (string.Equals(caminho, antigo, StringComparison.OrdinalIgnoreCase))
            return novo;
        var prefixo = antigo.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        return caminho.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase)
            ? novo.TrimEnd('\\', '/') + Path.DirectorySeparatorChar + caminho[prefixo.Length..]
            : caminho;
    }
}
