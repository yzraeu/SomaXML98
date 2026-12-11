using System.Text.Json;

namespace SomaXml98.Nucleo;

// Carrega e grava o config.json em %AppData%\SomaXml98 (o caminho pode ser trocado nos testes)
public sealed class ArmazenamentoConfig
{
    static readonly JsonSerializerOptions Opcoes = new() { WriteIndented = true };

    public static string CaminhoPadrao => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SomaXml98", "config.json");

    public string Arquivo { get; }

    public ArmazenamentoConfig(string? arquivo = null) => Arquivo = arquivo ?? CaminhoPadrao;

    public Config Carregar()
    {
        try
        {
            if (File.Exists(Arquivo))
            {
                var lida = JsonSerializer.Deserialize<Config>(File.ReadAllText(Arquivo)) ?? new Config();
                lida.MigrarFormatoAntigo();
                return lida;
            }
        }
        catch { /* arquivo corrompido: volta ao padrão */ }
        return new Config();
    }

    public void Salvar(Config config)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Arquivo)!);
            File.WriteAllText(Arquivo, JsonSerializer.Serialize(config, Opcoes));
        }
        catch { /* sem permissão para gravar: o programa continua funcionando */ }
    }
}
