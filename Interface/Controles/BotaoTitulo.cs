using System.Drawing;
using System.Windows.Forms;

namespace SomaXml98;

enum GlifoTitulo { Minimizar, Maximizar, Restaurar, Fechar }

// Botão da barra de título (minimizar, maximizar/restaurar, fechar), com o desenho feito pixel a pixel
class BotaoTitulo : Control
{
    public GlifoTitulo Glifo { get; set; }
    bool pressionado;

    public BotaoTitulo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Size = new Size(16, 14);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        pressionado = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        pressionado = false;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (pressionado)
        {
            pressionado = false;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Cl.Face);
        var r = new Rectangle(0, 0, Width, Height);
        if (pressionado)
            Bevel.Pressionado(g, r);
        else
            Bevel.Elevado(g, r);

        int d = pressionado ? 1 : 0; // o desenho "afunda" 1 pixel quando o botão é apertado
        using var preto = new SolidBrush(Color.Black);
        using var face = new SolidBrush(Cl.Face);

        switch (Glifo)
        {
            case GlifoTitulo.Minimizar:
                g.FillRectangle(preto, 4 + d, 9 + d, 6, 2);
                break;

            case GlifoTitulo.Maximizar:
                g.FillRectangle(preto, 3 + d, 3 + d, 9, 2);   // barra de título da janelinha
                g.FillRectangle(preto, 3 + d, 5 + d, 1, 5);   // lado esquerdo
                g.FillRectangle(preto, 11 + d, 5 + d, 1, 5);  // lado direito
                g.FillRectangle(preto, 3 + d, 9 + d, 9, 1);   // base
                break;

            case GlifoTitulo.Restaurar:
                // janelinha de trás
                g.FillRectangle(preto, 5 + d, 2 + d, 6, 2);
                g.FillRectangle(preto, 5 + d, 4 + d, 1, 1);
                g.FillRectangle(preto, 10 + d, 4 + d, 1, 3);
                g.FillRectangle(preto, 9 + d, 7 + d, 2, 1);
                // janelinha da frente
                g.FillRectangle(face, 3 + d, 5 + d, 6, 6);
                g.FillRectangle(preto, 3 + d, 5 + d, 6, 2);
                g.FillRectangle(preto, 3 + d, 7 + d, 1, 3);
                g.FillRectangle(preto, 8 + d, 7 + d, 1, 3);
                g.FillRectangle(preto, 3 + d, 10 + d, 6, 1);
                break;

            case GlifoTitulo.Fechar:
                for (int i = 0; i < 7; i++)
                {
                    g.FillRectangle(preto, 4 + d + i, 3 + d + i, 2, 1);
                    g.FillRectangle(preto, 10 + d - i, 3 + d + i, 2, 1);
                }
                break;
        }
    }
}
