using System.Globalization;

namespace SomaXml98.Nucleo.Testes;

// Pastas e XMLs de teste, apagados ao final
internal sealed class PastaTemporaria : IDisposable
{
    public string Caminho { get; } = Path.Combine(Path.GetTempPath(), "somaxml98-testes-" + Guid.NewGuid().ToString("N"));

    public PastaTemporaria() => Directory.CreateDirectory(Caminho);

    public string Subpasta(string nome)
    {
        var pasta = Path.Combine(Caminho, nome);
        Directory.CreateDirectory(pasta);
        return pasta;
    }

    public string Arquivo(string nome, string conteudo)
    {
        var arquivo = Path.Combine(Caminho, nome);
        File.WriteAllText(arquivo, conteudo);
        return arquivo;
    }

    public void Dispose()
    {
        try { Directory.Delete(Caminho, true); } catch { /* melhor esforço */ }
    }
}

// XML de uma NF-e com os campos que o programa lê
internal static class Nota
{
    public static string Xml(
        string numero = "123",
        string emissao = "2024-03-15T10:00:00-03:00",
        string emitCnpj = "12345678000199",
        string emitNome = "Empresa Alfa Ltda",
        string emitFantasia = "Alfa",
        string destNome = "Cliente Beta",
        string destCidade = "Cidade X",
        string destUf = "SP",
        params decimal[] pagamentos)
    {
        var vPag = string.Join("", pagamentos.Select(v =>
            $"<detPag><vPag>{v.ToString(CultureInfo.InvariantCulture)}</vPag></detPag>"));
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <nfeProc xmlns="http://www.portalfiscal.inf.br/nfe">
              <NFe>
                <infNFe Id="NFe35240312345678000199550010000001231000001234">
                  <ide><nNF>{numero}</nNF><dhEmi>{emissao}</dhEmi></ide>
                  <emit><CNPJ>{emitCnpj}</CNPJ><xNome>{emitNome}</xNome><xFant>{emitFantasia}</xFant></emit>
                  <dest>
                    <CNPJ>98765432000188</CNPJ>
                    <xNome>{destNome}</xNome>
                    <enderDest><xLgr>Rua Um</xLgr><xBairro>Centro</xBairro><xMun>{destCidade}</xMun><UF>{destUf}</UF></enderDest>
                  </dest>
                  <total><ICMSTot><vProd>90.00</vProd><vFrete>5.00</vFrete><vDesc>1.00</vDesc><vNF>94.00</vNF></ICMSTot></total>
                  <transp><transporta><xNome>Transportes Gama</xNome></transporta></transp>
                  <pag>{vPag}</pag>
                  <infAdic><infCpl>Observação</infCpl></infAdic>
                </infNFe>
              </NFe>
            </nfeProc>
            """;
    }
}
