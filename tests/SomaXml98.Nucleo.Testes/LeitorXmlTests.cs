using System.Xml.Linq;
using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class LeitorXmlTests
{
    static readonly XDocument Doc = XDocument.Parse(Nota.Xml());

    [Fact]
    public void LeCaminhoComVariasPartes()
    {
        Assert.Equal("Cidade X", LeitorXml.LerCaminho(Doc, "dest/enderDest/xMun"));
        Assert.Equal("Cliente Beta", LeitorXml.LerCaminho(Doc, "dest/xNome"));
    }

    [Fact]
    public void LeTagUnicaEmQualquerNivel()
    {
        Assert.Equal("123", LeitorXml.LerCaminho(Doc, "nNF"));
        Assert.Equal("94.00", LeitorXml.LerCaminho(Doc, "vNF"));
    }

    [Fact]
    public void LeAtributoComArroba()
    {
        Assert.Equal("NFe35240312345678000199550010000001231000001234", LeitorXml.LerCaminho(Doc, "infNFe/@Id"));
    }

    [Fact]
    public void CaminhoInexistenteDevolveVazio()
    {
        Assert.Equal("", LeitorXml.LerCaminho(Doc, "dest/inexistente"));
        Assert.Equal("", LeitorXml.LerCaminho(Doc, "infNFe/@NaoExiste"));
        Assert.Equal("", LeitorXml.LerCaminho(Doc, ""));
    }

    [Fact]
    public void ElementoComFilhosNaoViraTexto()
    {
        Assert.Equal("", LeitorXml.LerCaminho(Doc, "dest"));
    }
}
