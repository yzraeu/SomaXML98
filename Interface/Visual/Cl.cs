using System.Drawing;

namespace SomaXml98;

static class Cl
{
    public static readonly Color Face = Color.FromArgb(192, 192, 192);
    public static readonly Color Claro = Color.FromArgb(223, 223, 223);
    public static readonly Color Sombra = Color.FromArgb(128, 128, 128);
    public static readonly Color Dica = Color.FromArgb(255, 255, 225);
    public static readonly Color Desabilitado = Color.FromArgb(128, 128, 128);
    public static readonly Color Verde = Color.FromArgb(0, 100, 0);
    public static readonly Color FaixaA = Color.FromArgb(238, 238, 238);
    public static readonly Color FaixaB = Color.FromArgb(214, 214, 214);
    public static readonly Color TituloInativo1 = Color.FromArgb(128, 128, 128);
    public static readonly Color TituloInativo2 = Color.FromArgb(192, 192, 192);

    // Mudam conforme o esquema de cores escolhido nas Opções
    public static Color Titulo1 = Color.FromArgb(0, 0, 128);
    public static Color Titulo2 = Color.FromArgb(16, 132, 208);
    public static Color Selecao = Color.FromArgb(0, 0, 128);

    public static readonly (string Nome, Color A, Color B, Color Sel)[] Esquemas =
    {
        ("Clássico (azul)", Color.FromArgb(0, 0, 128), Color.FromArgb(16, 132, 208), Color.FromArgb(0, 0, 128)),
        ("Marinho", Color.FromArgb(0, 0, 64), Color.FromArgb(0, 64, 160), Color.FromArgb(0, 0, 96)),
        ("Verde-azulado", Color.FromArgb(0, 80, 80), Color.FromArgb(0, 160, 160), Color.FromArgb(0, 96, 96)),
        ("Bordô", Color.FromArgb(112, 0, 0), Color.FromArgb(208, 72, 72), Color.FromArgb(128, 0, 0)),
        ("Roxo", Color.FromArgb(64, 0, 112), Color.FromArgb(160, 96, 208), Color.FromArgb(80, 0, 128)),
        ("Cinza", Color.FromArgb(64, 64, 64), Color.FromArgb(160, 160, 160), Color.FromArgb(64, 64, 64))
    };

    public static void AplicarEsquema(string nome)
    {
        var e = Esquemas.FirstOrDefault(x => x.Nome == nome);
        if (e.Nome == null)
            e = Esquemas[0];
        Titulo1 = e.A;
        Titulo2 = e.B;
        Selecao = e.Sel;
    }

    public static Font Fonte = new("Microsoft Sans Serif", 8.25f);
    public static Font FonteNegrito = new("Microsoft Sans Serif", 8.25f, FontStyle.Bold);
    public static Font FonteRiscada = new("Microsoft Sans Serif", 8.25f, FontStyle.Strikeout);
    public static Font FonteNegritoRiscada = new("Microsoft Sans Serif", 8.25f, FontStyle.Bold | FontStyle.Strikeout);

    public static void DefinirFonte(float tamanho)
    {
        Fonte = new Font("Microsoft Sans Serif", tamanho);
        FonteNegrito = new Font("Microsoft Sans Serif", tamanho, FontStyle.Bold);
        FonteRiscada = new Font("Microsoft Sans Serif", tamanho, FontStyle.Strikeout);
        FonteNegritoRiscada = new Font("Microsoft Sans Serif", tamanho, FontStyle.Bold | FontStyle.Strikeout);
    }
}
