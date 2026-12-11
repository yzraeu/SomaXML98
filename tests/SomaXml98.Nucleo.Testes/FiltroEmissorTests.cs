using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class FiltroEmissorTests
{
    [Fact]
    public void FiltroVazioNaoFiltraNada()
    {
        Assert.True(FiltroEmissor.Confere("", "12345678000199", "Empresa", "Fantasia"));
    }

    [Fact]
    public void ConferePeloCnpjComOuSemFormatacao()
    {
        Assert.True(FiltroEmissor.Confere("12.345.678/0001-99", "12345678000199", "Empresa", "Fantasia"));
        Assert.True(FiltroEmissor.Confere("3456", "12345678000199", "Empresa", "Fantasia"));
    }

    [Fact]
    public void ConferePeloNomeSemDiferenciarMaiusculasEAcentos()
    {
        Assert.True(FiltroEmissor.Confere("joao", "11111111000111", "João da Silva", ""));
        Assert.True(FiltroEmissor.Confere("  EMPRESA ALFA  ", "11111111000111", "Empresa Alfa Ltda", ""));
    }

    [Fact]
    public void ConferePelaFantasia()
    {
        Assert.True(FiltroEmissor.Confere("alfa", "11111111000111", "Empresa Alfa Ltda", "Alfa"));
    }

    [Fact]
    public void AceitaVariosTermosSeparadosPorPontoEVirgula()
    {
        Assert.True(FiltroEmissor.Confere("Outra; Alfa", "11111111000111", "Empresa Alfa Ltda", ""));
        Assert.False(FiltroEmissor.Confere("Outra; Beta", "11111111000111", "Empresa Alfa Ltda", "Alfa"));
    }

    [Fact]
    public void NaoConfereQuandoNadaBate()
    {
        Assert.False(FiltroEmissor.Confere("9999", "11111111000111", "Empresa Alfa Ltda", "Alfa"));
        Assert.False(FiltroEmissor.Confere("Beta", "11111111000111", "Empresa Alfa Ltda", "Alfa"));
    }
}
