using System.Drawing;
using System.Windows.Forms;

namespace SomaXml98;

// Divisor arrastável entre a área das pastas e os resultados, com relevo clássico
class DivisorClassico : Splitter
{
    public DivisorClassico()
    {
        Dock = DockStyle.Top;
        Height = 6;
        MinSize = 80;    // altura mínima da área das pastas
        MinExtra = 140;  // espaço mínimo que sobra para os resultados
        BackColor = Cl.Face;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        int y = Height / 2;
        using var sombra = new Pen(Cl.Sombra);
        using var branco = new Pen(Color.White);
        g.DrawLine(sombra, 4, y - 1, Width - 5, y - 1);
        g.DrawLine(branco, 4, y, Width - 5, y);
    }
}
