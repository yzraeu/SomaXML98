using System.Drawing;
using System.Windows.Forms;

namespace SomaXml98;

// Campo da barra de status, com borda "afundada" de 1 pixel
class CampoStatus : Label
{
    public CampoStatus()
    {
        AutoSize = false;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(4, 0, 4, 0);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        int x1 = Width - 1, y1 = Height - 1;
        using var sombra = new Pen(Cl.Sombra);
        using var branco = new Pen(Color.White);
        g.DrawLine(sombra, 0, 0, x1 - 1, 0);
        g.DrawLine(sombra, 0, 0, 0, y1 - 1);
        g.DrawLine(branco, 0, y1, x1, y1);
        g.DrawLine(branco, x1, 0, x1, y1);
    }
}
