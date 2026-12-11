using Xunit;

namespace SomaXml98.Nucleo.Testes;

public class ConfigTests
{
    [Fact]
    public void CarregaPadroesQuandoOArquivoNaoExiste()
    {
        using var pasta = new PastaTemporaria();
        var armazenamento = new ArmazenamentoConfig(Path.Combine(pasta.Caminho, "config.json"));

        var config = armazenamento.Carregar();

        Assert.Equal("Clássico (azul)", config.EsquemaTitulo);
        Assert.Equal(8.25f, config.TamanhoFonte);
        Assert.True(config.ZeradasDesmarcadas);
        Assert.True(config.IncluirSubpastas);
        Assert.Empty(config.PastasConcluidas);
    }

    [Fact]
    public void SalvaECarregaAsConfiguracoes()
    {
        using var pasta = new PastaTemporaria();
        var arquivo = Path.Combine(pasta.Caminho, "sub", "config.json");
        var armazenamento = new ArmazenamentoConfig(arquivo);
        var salva = new Config
        {
            ColCliente = false,
            EsquemaTitulo = "Verde-azulado",
            TamanhoFonte = 10f,
            AlturaLinha = 28,
            FormatoData = "yyyy-MM-dd",
            FiltrarEmissor = true,
            EmissorFiltro = "12345678000199",
            PastasConcluidas = { "C:\\Pasta A" },
            PastasMovidas = { ["C:\\Destino"] = "C:\\Origem" },
        };
        salva.Extras.Add(new ColunaXml { Id = "frete", Titulo = "Frete", Caminho = "ICMSTot/vFrete", Numerica = true });
        salva.OrdemColunas.AddRange(new[] { "total", "notas", "cliente", "cidade", "emissao", "x:frete" });

        armazenamento.Salvar(salva);
        var lida = armazenamento.Carregar();

        Assert.True(File.Exists(arquivo));
        Assert.False(lida.ColCliente);
        Assert.Equal("Verde-azulado", lida.EsquemaTitulo);
        Assert.Equal(10f, lida.TamanhoFonte);
        Assert.Equal(28, lida.AlturaLinha);
        Assert.Equal("yyyy-MM-dd", lida.FormatoData);
        Assert.True(lida.FiltrarEmissor);
        Assert.Equal("12345678000199", lida.EmissorFiltro);
        Assert.Equal(new[] { "C:\\Pasta A" }, lida.PastasConcluidas);
        Assert.Equal("C:\\Origem", lida.PastasMovidas["C:\\Destino"]);
        var extra = Assert.Single(lida.Extras);
        Assert.Equal(("frete", "Frete", "ICMSTot/vFrete", true), (extra.Id, extra.Titulo, extra.Caminho, extra.Numerica));
        Assert.Equal(salva.OrdemColunas, lida.OrdemColunas);
    }

    [Fact]
    public void MigraOFormatoAntigoDeConcluidas()
    {
        using var pasta = new PastaTemporaria();
        var arquivo = pasta.Arquivo("config.json", """
            {
              "Concluidas": {
                "C:\\Pasta A": "C:\\Origem A",
                "C:\\Pasta B": ""
              },
              "TamanhoFonte": 9.0
            }
            """);
        var config = new ArmazenamentoConfig(arquivo).Carregar();

        Assert.Equal(new[] { "C:\\Pasta A", "C:\\Pasta B" }, config.PastasConcluidas);
        Assert.Equal("C:\\Origem A", config.PastasMovidas["C:\\Pasta A"]);
        Assert.False(config.PastasMovidas.ContainsKey("C:\\Pasta B"));
        Assert.Empty(config.Concluidas);
        Assert.True(config.EstaConcluida("c:\\pasta a")); // sem diferenciar maiúsculas
        Assert.Equal(9f, config.TamanhoFonte);            // o resto do arquivo é preservado
    }

    [Fact]
    public void ArquivoCorrompidoVoltaAoPadrao()
    {
        using var pasta = new PastaTemporaria();
        var arquivo = pasta.Arquivo("config.json", "{ isto não é json");
        var config = new ArmazenamentoConfig(arquivo).Carregar();

        Assert.Equal("Clássico (azul)", config.EsquemaTitulo);
        Assert.True(config.ColNotas);
    }

    [Fact]
    public void ClonarCopiaOsDadosSemCompartilharListas()
    {
        var original = new Config { EmissorFiltro = "Alfa" };
        original.Extras.Add(new ColunaXml { Id = "x", Titulo = "X", Caminho = "x" });

        var copia = original.Clonar();
        copia.Extras.Add(new ColunaXml { Id = "y", Titulo = "Y", Caminho = "y" });
        copia.EmissorFiltro = "Beta";

        Assert.Single(original.Extras);
        Assert.Equal(2, copia.Extras.Count);
        Assert.Equal("Alfa", original.EmissorFiltro);
    }
}

public class ConfigColunasTests
{
    [Fact]
    public void OrdemPadraoDasColunas()
    {
        var config = new Config();
        Assert.Equal(new[] { "notas", "emissao", "cliente", "cidade", "total" }, config.IdsEmOrdem());
        Assert.True(config.EstaVisivel("notas"));
        Assert.False(config.EstaVisivel("x:inexistente"));
    }

    [Fact]
    public void ColunasExtrasEntramAntesDoTotal()
    {
        var config = new Config();
        config.Extras.Add(new ColunaXml { Id = "a", Titulo = "A", Caminho = "a" });
        config.Extras.Add(new ColunaXml { Id = "b", Titulo = "B", Caminho = "b" });

        Assert.Equal(new[] { "notas", "emissao", "cliente", "cidade", "x:a", "x:b", "total" }, config.IdsEmOrdem());
        Assert.True(config.EstaVisivel("x:a"));
    }

    [Fact]
    public void OrdemSalvaValeParaAsColunasConhecidas()
    {
        var config = new Config { OrdemColunas = new List<string> { "total", "desconhecida", "notas" } };

        Assert.Equal(new[] { "total", "notas", "emissao", "cliente", "cidade" }, config.IdsEmOrdem());
    }

    [Fact]
    public void VisibilidadeERotuloDeColunaExtra()
    {
        var config = new Config();
        config.Extras.Add(new ColunaXml { Id = "frete", Titulo = "Frete", Caminho = "ICMSTot/vFrete" });

        config.DefinirVisivel("x:frete", false);

        Assert.False(config.EstaVisivel("x:frete"));
        Assert.Equal("Frete     [ICMSTot/vFrete]", config.RotuloColuna("x:frete"));
    }
}

public class ConfigPastasTests
{
    [Fact]
    public void MarcarConcluidaNaoDuplicaEIgnoraMaiusculas()
    {
        var config = new Config();

        config.DefinirConcluida("C:\\Pasta", true);
        config.DefinirConcluida("c:\\pasta", true);

        Assert.Single(config.PastasConcluidas);
        Assert.True(config.EstaConcluida("C:\\PASTA"));
    }

    [Fact]
    public void RenomearCaminhoLevaConcluidaEMovidaParaONovo()
    {
        var config = new Config();
        config.DefinirConcluida("C:\\Pasta", true);
        config.MarcarMovida("C:\\Pasta", "C:\\Origem");

        config.RenomearCaminho("C:\\Pasta", "D:\\Nova");

        Assert.False(config.EstaConcluida("C:\\Pasta"));
        Assert.True(config.EstaConcluida("D:\\Nova"));
        Assert.Equal("C:\\Origem", config.OrigemMovida("D:\\Nova"));
        Assert.Equal("", config.OrigemMovida("C:\\Pasta"));
    }

    [Fact]
    public void RemoverMovidaIgnoraMaiusculas()
    {
        var config = new Config();
        config.MarcarMovida("C:\\Pasta", "C:\\Origem");

        config.RemoverMovida("c:\\pasta");

        Assert.Empty(config.PastasMovidas);
        Assert.Equal("", config.OrigemMovida("C:\\Pasta"));
    }
}
