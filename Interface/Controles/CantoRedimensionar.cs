using System.Drawing;
using System.Windows.Forms;

namespace SomaXml98;

// Desenho das três listras no canto da barra de status (apenas visual, sem interação).
// A janela é redimensionada pelas bordas, como sempre.
class CantoRedimensionar : Control
{
    public CantoRedimensionar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Size = new Size(16, 16);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Cl.Face);

        using var sombra = new Pen(Cl.Sombra);
        using var branco = new Pen(Color.White);
        int w = Width - 2, h = Height - 2; // deixa 1 pixel de folga na borda
        foreach (int o in new[] { 4, 8, 12 })
        {
            g.DrawLine(sombra, w - o, h, w, h - o);                // listra escura
            g.DrawLine(branco, w - o + 1, h, w, h - o + 1);        // brilho ao lado
        }
    }

    // O mouse "atravessa" o desenho: clicar aqui não faz nada
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x84) // WM_NCHITTEST
        {
            m.Result = (IntPtr)(-1); // HTTRANSPARENT
            return;
        }
        base.WndProc(ref m);
    }
}
