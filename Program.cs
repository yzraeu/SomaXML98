using System.Windows.Forms;

namespace SomaXml98;

static class Program
{
    [STAThread]
    static void Main()
    {
        // De propósito, sem Application.EnableVisualStyles(): assim os controles do sistema
        // (botões, barras de rolagem, caixas) ficam com o visual clássico, estilo Windows 98.
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}
