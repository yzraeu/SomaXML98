using System.Drawing;
using System.Windows.Forms;

namespace SomaXml98;

// Abas no estilo clássico do Windows 98: relevo 3D com fundo cinza
class AbasClassicas : Panel
{
    const int AlturaAba = 22;

    readonly List<string> titulos = new();
    readonly List<Panel> paginas = new();
    int selecionada;

    public AbasClassicas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Cl.Face;
        Padding = new Padding(4, AlturaAba + 4, 4, 4); // reserva o espaço da fileira de abas e da moldura
    }

    // Cria uma aba nova e devolve a "página" onde os controles dela devem ser colocados
    public Panel AdicionarAba(string titulo)
    {
        var pagina = new Panel { Dock = DockStyle.Fill, BackColor = Cl.Face, Visible = paginas.Count == 0 };
        titulos.Add(titulo);
        paginas.Add(pagina);
        Controls.Add(pagina);
        Invalidate();
        return pagina;
    }

    void Selecionar(int indice)
    {
        if (indice < 0 || indice >= paginas.Count || indice == selecionada)
            return;

        paginas[selecionada].Visible = false;
        selecionada = indice;
        paginas[selecionada].Visible = true;
        Invalidate();
    }

    // Posição de cada aba: a selecionada é maior e cobre a moldura embaixo dela
    List<Rectangle> CalcularAbas()
    {
        var lista = new List<Rectangle>();
        int x = 4;
        for (int i = 0; i < titulos.Count; i++)
        {
            int largura = TextRenderer.MeasureText(titulos[i], Font).Width + 22;
            lista.Add(i == selecionada
                ? new Rectangle(x - 2, 0, largura + 4, AlturaAba + 2)
                : new Rectangle(x, 2, largura, AlturaAba - 1));
            x += largura;
        }
        return lista;
    }

    void DesenharAba(Graphics g, Rectangle r, string texto, bool ativa)
    {
        using var branco = new Pen(Color.White);
        using var claro = new Pen(Cl.Claro);
        using var sombra = new Pen(Cl.Sombra);
        using var preto = new Pen(Color.Black);
        using var face = new SolidBrush(Cl.Face);
        using var pixelBranco = new SolidBrush(Color.White);
        using var pixelPreto = new SolidBrush(Color.Black);

        int x0 = r.X, y0 = r.Y, x1 = r.Right - 1;
        int fundoAte = ativa ? r.Bottom - 1 : r.Bottom - 2;   // a aba ativa cobre a moldura; as outras não
        int lateraisAte = ativa ? AlturaAba : r.Bottom - 2;

        g.FillRectangle(face, x0 + 1, y0 + 1, r.Width - 2, fundoAte - y0);

        // esquerda e topo: claros
        g.DrawLine(branco, x0, y0 + 2, x0, lateraisAte);
        g.DrawLine(claro, x0 + 1, y0 + 2, x0 + 1, lateraisAte);
        g.DrawLine(branco, x0 + 2, y0, x1 - 2, y0);
        g.DrawLine(claro, x0 + 2, y0 + 1, x1 - 2, y0 + 1);
        g.FillRectangle(pixelBranco, x0 + 1, y0 + 1, 1, 1);

        // direita: escura
        g.DrawLine(preto, x1, y0 + 2, x1, lateraisAte);
        g.DrawLine(sombra, x1 - 1, y0 + 2, x1 - 1, lateraisAte);
        g.FillRectangle(pixelPreto, x1 - 1, y0 + 1, 1, 1);

        TextRenderer.DrawText(g, texto, Font,
            new Rectangle(x0, y0 + (ativa ? 0 : 1), r.Width, ativa ? AlturaAba - 1 : r.Height - 2),
            Color.Black,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;

        // moldura da página, em relevo (igual à dos botões)
        Bevel.Elevado(g, new Rectangle(0, AlturaAba, Width, Height - AlturaAba));

        var retangulos = CalcularAbas();
        for (int i = 0; i < retangulos.Count; i++)
            if (i != selecionada)
                DesenharAba(g, retangulos[i], titulos[i], false);

        // a selecionada por último, para cobrir a moldura embaixo dela
        if (selecionada < retangulos.Count)
            DesenharAba(g, retangulos[selecionada], titulos[selecionada], true);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
            return;

        var retangulos = CalcularAbas();
        for (int i = 0; i < retangulos.Count; i++)
            if (retangulos[i].Contains(e.Location))
            {
                Selecionar(i);
                return;
            }
    }
}
