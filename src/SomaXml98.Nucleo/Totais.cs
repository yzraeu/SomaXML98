namespace SomaXml98.Nucleo;

// Somas exibidas na tabela e na barra de status
public static class Totais
{
    // Soma as notas marcadas; cada nota conta uma vez, mesmo se aparecer em duas pastas
    public static (int Marcadas, decimal Soma) Contar(IEnumerable<NotaXml> notas)
    {
        int marcadas = 0;
        decimal soma = 0;
        foreach (var nota in notas)
            if (nota.Marcada)
            {
                marcadas++;
                soma += nota.Total;
            }
        return (marcadas, soma);
    }
}
