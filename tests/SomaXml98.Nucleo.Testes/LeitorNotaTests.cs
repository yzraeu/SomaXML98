using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class LeitorNotaTests
{
    static NotaXml? Ler(string xml, out List<string> erros, Config? config = null)
    {
        using var pasta = new PastaTemporaria();
        var arquivo = pasta.Arquivo("nota.xml", xml);
        erros = new List<string>();
        return new LeitorNota(config ?? new Config()).Ler(arquivo, erros);
    }

    [Fact]
    public void LeTodosOsPagamentosDaNota()
    {
        var nota = Ler(Nota.Xml(pagamentos: new[] { 10.50m, 20.25m }), out var erros);

        Assert.NotNull(nota);
        Assert.Empty(erros);
        Assert.Equal(new[] { 10.50m, 20.25m }, nota!.Valores);
        Assert.Equal(30.75m, nota.Total);
        Assert.True(nota.Marcada);
    }

    [Fact]
    public void NotaZeradaComecaDesmarcada()
    {
        var nota = Ler(Nota.Xml(pagamentos: new[] { 0m }), out _);

        Assert.NotNull(nota);
        Assert.Equal(0m, nota!.Total);
        Assert.False(nota.Marcada);
    }

    [Fact]
    public void NotaZeradaFicaMarcadaQuandoAOpcaoEstaDesligada()
    {
        var config = new Config { ZeradasDesmarcadas = false };
        var nota = Ler(Nota.Xml(pagamentos: new[] { 0m }), out _, config);

        Assert.NotNull(nota);
        Assert.True(nota!.Marcada);
    }

    [Fact]
    public void NotaSemPagamentoTemTotalZeroEComecaDesmarcada()
    {
        var nota = Ler(Nota.Xml(), out _);

        Assert.NotNull(nota);
        Assert.Empty(nota!.Valores);
        Assert.Equal(0m, nota.Total);
        Assert.False(nota.Marcada);
    }

    [Fact]
    public void XmlInvalidoRegistraErroEDevolveNull()
    {
        var nota = Ler("<nfeProc><NFe>", out var erros);

        Assert.Null(nota);
        Assert.Single(erros);
        Assert.StartsWith("nota.xml: ", erros[0]);
    }

    [Fact]
    public void XmlSemNumeroDaNotaNaoEhNFe()
    {
        var xml = Nota.Xml().Replace("<nNF>123</nNF>", "");
        var nota = Ler(xml, out var erros);

        Assert.Null(nota);
        Assert.Empty(erros); // quem chamou decide avisar; o leitor só devolve null
    }

    [Fact]
    public void LeIdentificacaoDestinatarioEEmitente()
    {
        var nota = Ler(Nota.Xml(numero: "77", destNome: "Cliente Zeta", destCidade: "São Paulo"), out _);

        Assert.NotNull(nota);
        Assert.Equal("77", nota!.Numero);
        Assert.Equal(new DateTime(2024, 3, 15), nota.Data);
        Assert.Equal("Cliente Zeta", nota.Cliente);
        Assert.Equal("São Paulo", nota.Cidade);
        Assert.Equal("12345678000199", nota.EmitCnpj);
        Assert.Equal("Empresa Alfa Ltda", nota.EmitNome);
        Assert.Equal("Alfa", nota.EmitFantasia);
    }

    [Fact]
    public void LeColunasExtrasPorCaminhoEFormataNumero()
    {
        var config = new Config();
        config.Extras.Add(new ColunaXml { Id = "uf", Titulo = "UF destino", Caminho = "dest/enderDest/UF" });
        config.Extras.Add(new ColunaXml { Id = "frete", Titulo = "Frete", Caminho = "ICMSTot/vFrete", Numerica = true });
        config.Extras.Add(new ColunaXml { Id = "chave", Titulo = "Chave", Caminho = "infNFe/@Id" });

        var nota = Ler(Nota.Xml(pagamentos: new[] { 94m }), out _, config);

        Assert.NotNull(nota);
        Assert.Equal("SP", nota!.Extras["uf"]);
        Assert.Equal("5,00", nota.Extras["frete"]);
        Assert.Equal("NFe35240312345678000199550010000001231000001234", nota.Extras["chave"]);
    }

    [Fact]
    public void FiltrarEmissorDesmarcaNotasDeOutroEmitente()
    {
        var config = new Config { FiltrarEmissor = true, EmissorFiltro = "12345678000199" };

        var daCasa = Ler(Nota.Xml(pagamentos: new[] { 10m }), out _, config);
        var deOutro = Ler(Nota.Xml(emitCnpj: "11111111000111", emitNome: "Outra Empresa", emitFantasia: "Outra", pagamentos: new[] { 10m }), out _, config);

        Assert.NotNull(daCasa);
        Assert.NotNull(deOutro);
        Assert.True(daCasa!.Marcada);
        Assert.False(deOutro!.Marcada);
    }
}
