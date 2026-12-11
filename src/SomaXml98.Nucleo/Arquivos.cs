namespace SomaXml98.Nucleo;

// Operações de arquivos que não dependem da interface
public static class Arquivos
{
    // Move uma pasta inteira. Entre discos diferentes, copia tudo e só então apaga a origem.
    public static void MoverDiretorio(string origem, string destino)
    {
        var pai = Path.GetDirectoryName(destino);
        if (!string.IsNullOrEmpty(pai))
            Directory.CreateDirectory(pai);

        try
        {
            Directory.Move(origem, destino);
            return;
        }
        catch (IOException) when (!string.Equals(Path.GetPathRoot(origem), Path.GetPathRoot(destino), StringComparison.OrdinalIgnoreCase))
        {
            // outro disco: segue para a cópia
        }

        try
        {
            CopiarDiretorio(origem, destino);
        }
        catch
        {
            try { Directory.Delete(destino, true); } catch { /* limpeza de uma cópia incompleta */ }
            throw;
        }
        Directory.Delete(origem, true);
    }

    static void CopiarDiretorio(string origem, string destino)
    {
        Directory.CreateDirectory(destino);
        foreach (var arquivo in Directory.GetFiles(origem))
            File.Copy(arquivo, Path.Combine(destino, Path.GetFileName(arquivo)));
        foreach (var sub in Directory.GetDirectories(origem))
            CopiarDiretorio(sub, Path.Combine(destino, Path.GetFileName(sub)));
    }
}
