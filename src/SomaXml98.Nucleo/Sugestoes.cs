namespace SomaXml98.Nucleo;

// Sugestões prontas de tags do XML da NF-e
public static class Sugestoes
{
    static ColunaXml Nova(string id, string titulo, string caminho, bool numerica = false) =>
        new() { Id = id, Titulo = titulo, Caminho = caminho, Numerica = numerica };

    public static readonly List<ColunaXml> Todas = new()
    {
        Nova("cnpj_dest", "CNPJ destino", "dest/CNPJ"),
        Nova("cpf_dest", "CPF destino", "dest/CPF"),
        Nova("uf_dest", "UF destino", "dest/enderDest/UF"),
        Nova("end_dest", "Endereço destino", "dest/enderDest/xLgr"),
        Nova("bairro_dest", "Bairro destino", "dest/enderDest/xBairro"),
        Nova("fone_dest", "Telefone destino", "dest/enderDest/fone"),
        Nova("emitente", "Emitente", "emit/xNome"),
        Nova("fantasia_emit", "Nome fantasia emitente", "emit/xFant"),
        Nova("cnpj_emit", "CNPJ emitente", "emit/CNPJ"),
        Nova("natop", "Natureza da operação", "natOp"),
        Nova("modelo", "Modelo", "mod"),
        Nova("serie", "Série", "serie"),
        Nova("vnf", "Valor total da nota (vNF)", "vNF", true),
        Nova("vprod", "Valor dos produtos (vProd)", "ICMSTot/vProd", true),
        Nova("vfrete", "Frete (vFrete)", "ICMSTot/vFrete", true),
        Nova("vdesc", "Desconto (vDesc)", "ICMSTot/vDesc", true),
        Nova("transp", "Transportadora", "transporta/xNome"),
        Nova("placa", "Placa do veículo", "veicTransp/placa"),
        Nova("pesob", "Peso bruto (kg)", "vol/pesoB", true),
        Nova("qvol", "Volumes", "vol/qVol", true),
        Nova("chave", "Chave de acesso", "infNFe/@Id"),
        Nova("infcpl", "Informações complementares", "infCpl")
    };
}
