using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class ArquivosTests
{
    [Fact]
    public void MoveAPastaComOsArquivosParaODestino()
    {
        using var pasta = new PastaTemporaria();
        var origem = pasta.Subpasta("Origem");
        pasta.Arquivo("Origem/nota.xml", Nota.Xml(pagamentos: new[] { 10m }));
        var destino = Path.Combine(pasta.Caminho, "Destino", "Nova");

        Arquivos.MoverDiretorio(origem, destino);

        Assert.False(Directory.Exists(origem));
        Assert.True(File.Exists(Path.Combine(destino, "nota.xml")));
    }
}
