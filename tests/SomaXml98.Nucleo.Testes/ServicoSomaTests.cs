using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class ServicoSomaTests
{
    static Config ConfigPadrao() => new() { IncluirSubpastas = true, ZeradasDesmarcadas = true };

    [Fact]
    public void SomaPorPastaETotalGeral()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        pasta.Arquivo("A/1.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        pasta.Arquivo("A/2.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m, 5m }));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { a });

        var grupo = Assert.Single(soma.Pastas);
        Assert.True(grupo.Existe);
        Assert.False(grupo.Avulsos);
        Assert.Equal(2, grupo.Notas.Count);
        Assert.Equal((2, 35m), Totais.Contar(grupo.Notas));
        Assert.Equal((2, 35m), Totais.Contar(soma.Notas));
        Assert.Empty(soma.Erros);
    }

    [Fact]
    public void NotaDesmarcadaSaiDaSomaDaPastaEDoTotalGeral()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        pasta.Arquivo("A/1.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        pasta.Arquivo("A/2.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m }));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { a });
        var grupo = Assert.Single(soma.Pastas);
        grupo.Notas.Single(n => n.Numero == "1").Marcada = false;

        Assert.Equal((1, 20m), Totais.Contar(grupo.Notas));
        Assert.Equal((1, 20m), Totais.Contar(soma.Notas));
    }

    [Fact]
    public void PastasAninhadasNaoDuplicamNotas()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        var sub = pasta.Subpasta("A/Sub");
        pasta.Arquivo("A/1.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        pasta.Arquivo("A/Sub/2.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m }));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { a, sub });

        Assert.Equal(2, soma.Pastas.Count);
        Assert.Equal(3, soma.Pastas.Sum(p => p.Notas.Count)); // a subpasta aparece nas duas pastas
        Assert.Equal(2, soma.Notas.Count);                    // mas cada arquivo é lido uma vez
        Assert.Equal((2, 30m), Totais.Contar(soma.Notas));
        Assert.True(soma.TemPastasAninhadas);

        // a nota é o mesmo objeto nos dois grupos: desmarcar em um reflete no outro
        var nota = soma.Pastas[0].Notas.Single(n => n.Numero == "2");
        nota.Marcada = false;
        Assert.Same(nota, soma.Pastas[1].Notas.Single());
        Assert.Equal((1, 10m), Totais.Contar(soma.Notas));
    }

    [Fact]
    public void XmlsAvulsosFormamUmUnicoGrupo()
    {
        using var pasta = new PastaTemporaria();
        var um = pasta.Arquivo("um.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        var dois = pasta.Arquivo("dois.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m }));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { um, dois });

        var grupo = Assert.Single(soma.Pastas);
        Assert.True(grupo.Avulsos);
        Assert.Equal(2, grupo.Notas.Count);
        Assert.Equal((2, 30m), Totais.Contar(soma.Notas));
    }

    [Fact]
    public void ArquivoAvulsoQueNaoEhNFeRegistraAviso()
    {
        using var pasta = new PastaTemporaria();
        var arquivo = pasta.Arquivo("outro.xml", "<root><x>1</x></root>");

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { arquivo });

        Assert.Empty(soma.Notas);
        var erro = Assert.Single(soma.Erros);
        Assert.Contains("não parece ser uma NF-e", erro);
    }

    [Fact]
    public void PastaInexistenteApareceComAviso()
    {
        var inexistente = Path.Combine(Path.GetTempPath(), "somaxml98-nao-existe-" + Guid.NewGuid().ToString("N"));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { inexistente });

        var grupo = Assert.Single(soma.Pastas);
        Assert.False(grupo.Existe);
        Assert.Contains($"Pasta não encontrada: {inexistente}", soma.Erros);
    }

    [Fact]
    public void ArquivoAvulsoInexistenteApareceComAviso()
    {
        var inexistente = Path.Combine(Path.GetTempPath(), "somaxml98-nao-existe-" + Guid.NewGuid().ToString("N") + ".xml");

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { inexistente });

        var grupo = Assert.Single(soma.Pastas);
        Assert.True(grupo.Avulsos);
        Assert.Contains($"Arquivo não encontrado: {inexistente}", soma.Erros);
    }

    [Fact]
    public void PreservaMarcacaoAoRelerOsXmls()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        var primeiro = pasta.Arquivo("A/1.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        pasta.Arquivo("A/2.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m }));

        var opcoes = new ServicoSoma(ConfigPadrao());
        var marcacao = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase) { [primeiro] = false };

        var soma = opcoes.Somar(new[] { a }, marcacao);

        var grupo = Assert.Single(soma.Pastas);
        Assert.False(grupo.Notas.Single(n => n.Numero == "1").Marcada);
        Assert.True(grupo.Notas.Single(n => n.Numero == "2").Marcada);
    }

    [Fact]
    public void SemSubpastasLeSomenteAArvoreDaPastaEscolhida()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        pasta.Subpasta("A/Sub");
        pasta.Arquivo("A/1.xml", Nota.Xml(numero: "1", pagamentos: new[] { 10m }));
        pasta.Arquivo("A/Sub/2.xml", Nota.Xml(numero: "2", pagamentos: new[] { 20m }));

        var soma = new ServicoSoma(new Config { IncluirSubpastas = false }).Somar(new[] { a });

        var grupo = Assert.Single(soma.Pastas);
        var nota = Assert.Single(grupo.Notas);
        Assert.Equal("1", nota.Numero);
    }

    [Fact]
    public void NotasZeradasComecamDesmarcadasNaSoma()
    {
        using var pasta = new PastaTemporaria();
        var a = pasta.Subpasta("A");
        pasta.Arquivo("A/zero.xml", Nota.Xml(numero: "1", pagamentos: new[] { 0m }));
        pasta.Arquivo("A/cheia.xml", Nota.Xml(numero: "2", pagamentos: new[] { 10m }));

        var soma = new ServicoSoma(ConfigPadrao()).Somar(new[] { a });

        var grupo = Assert.Single(soma.Pastas);
        Assert.False(grupo.Notas.Single(n => n.Numero == "1").Marcada);
        Assert.True(grupo.Notas.Single(n => n.Numero == "2").Marcada);
        Assert.Equal((1, 10m), Totais.Contar(grupo.Notas));
    }
}
