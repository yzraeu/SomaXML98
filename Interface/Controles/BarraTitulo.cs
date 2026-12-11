using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SomaXml98;

// Barra de título azul em degradê, com ícone e arrastar para mover a janela
class BarraTitulo : Panel
{
    public string Titulo { get; set; } = "";
    public bool Ativa { get; set; } = true;

    [DllImport("user32.dll")]
    static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    public BarraTitulo()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var r = ClientRectangle;
        if (r.Width <= 0 || r.Height <= 0)
            return;

        var cor1 = Ativa ? Cl.Titulo1 : Cl.TituloInativo1;
        var cor2 = Ativa ? Cl.Titulo2 : Cl.TituloInativo2;
        using (var pincel = new LinearGradientBrush(r, cor1, cor2, LinearGradientMode.Horizontal))
            g.FillRectangle(pincel, r);

        Icones.Desenhar(g, Icones.Calculadora, 3, (Height - 16) / 2);
        TextRenderer.DrawText(g, Titulo, Cl.FonteNegrito,
            new Rectangle(24, 0, Math.Max(10, Width - 24 - 64), Height),
            Ativa ? Color.White : Cl.Face,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && FindForm() is Form janela && janela.WindowState != FormWindowState.Maximized)
        {
            ReleaseCapture();
            SendMessage(janela.Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
        }
    }
}
