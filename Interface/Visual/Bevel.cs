using System.Drawing;

namespace SomaXml98;

// Bordas em relevo, como nas janelas e botões antigos
static class Bevel
{
    public static void Elevado(Graphics g, Rectangle r)
    {
        int x0 = r.X, y0 = r.Y, x1 = r.Right - 1, y1 = r.Bottom - 1;
        using var branco = new Pen(Color.White);
        using var claro = new Pen(Cl.Claro);
        using var sombra = new Pen(Cl.Sombra);
        using var preto = new Pen(Color.Black);

        // contorno externo
        g.DrawLine(branco, x0, y0, x1 - 1, y0);
        g.DrawLine(branco, x0, y0, x0, y1 - 1);
        g.DrawLine(preto, x0, y1, x1, y1);
        g.DrawLine(preto, x1, y0, x1, y1);
        // contorno interno
        g.DrawLine(claro, x0 + 1, y0 + 1, x1 - 2, y0 + 1);
        g.DrawLine(claro, x0 + 1, y0 + 1, x0 + 1, y1 - 2);
        g.DrawLine(sombra, x0 + 1, y1 - 1, x1 - 1, y1 - 1);
        g.DrawLine(sombra, x1 - 1, y0 + 1, x1 - 1, y1 - 1);
    }

    // Botão apertado: moldura cinza escura de 1 pixel
    public static void Pressionado(Graphics g, Rectangle r)
    {
        using var sombra = new Pen(Cl.Sombra);
        g.DrawRectangle(sombra, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
