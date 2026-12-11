using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

class JanelaClassica : Form
{
    protected readonly Panel Conteudo = new() { Dock = DockStyle.Fill };
    readonly BarraTitulo barra = new();
    readonly BotaoTitulo fechar = new() { Glifo = GlifoTitulo.Fechar };

    public JanelaClassica(string titulo)
    {
        Text = titulo;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Cl.Face;
        ForeColor = Color.Black;
        Font = Cl.Fonte;
        Padding = new Padding(4);
        DoubleBuffered = true;

        barra.Titulo = titulo;
        barra.Dock = DockStyle.Top;
        barra.Height = 20;
        barra.Controls.Add(fechar);
        barra.Resize += (_, _) => fechar.Location = new Point(barra.Width - 18, (barra.Height - 14) / 2);
        fechar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        // O controle que preenche vem primeiro; a barra (adicionada por último) fica no topo
        Controls.Add(Conteudo);
        Controls.Add(barra);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Bevel.Elevado(e.Graphics, new Rectangle(0, 0, Width, Height));
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected static void AbrirLink(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Não foi possível abrir o link:\n" + url + "\n\n" + ex.Message,
                Info.Nome, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
