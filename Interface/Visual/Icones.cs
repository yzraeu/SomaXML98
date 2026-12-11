using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SomaXml98;

// Ícones de 16x16 pixels, desenhados "no braço"
static class Icones
{
    static readonly Dictionary<char, Color> Paleta = new()
    {
        ['k'] = Color.FromArgb(0, 0, 0),
        ['g'] = Color.FromArgb(128, 128, 128),
        ['l'] = Color.FromArgb(192, 192, 192),
        ['w'] = Color.FromArgb(255, 255, 255),
        ['y'] = Color.FromArgb(255, 255, 0),
        ['Y'] = Color.FromArgb(255, 255, 160),
        ['o'] = Color.FromArgb(128, 128, 0),
        ['b'] = Color.FromArgb(0, 0, 255),
        ['n'] = Color.FromArgb(0, 0, 128),
        ['r'] = Color.FromArgb(255, 0, 0),
        ['G'] = Color.FromArgb(0, 128, 0),
        ['p'] = Color.FromArgb(0, 255, 0),
        ['a'] = Color.FromArgb(255, 140, 0),
        ['m'] = Color.FromArgb(224, 0, 128),
        ['v'] = Color.FromArgb(112, 0, 176),
        ['q'] = Color.FromArgb(0, 200, 64)
    };

    static Bitmap Criar(string[] linhas)
    {
        int n = linhas.Length; // 16 ou 32 pixels
        var bmp = new Bitmap(n, n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                char ch = linhas[y][x];
                if (ch != '.')
                    bmp.SetPixel(x, y, Paleta[ch]);
            }
        return bmp;
    }

    // Desenha o ícone sem suavização (pixels nítidos)
    public static void Desenhar(Graphics g, Bitmap b, int x, int y)
    {
        var interpolacao = g.InterpolationMode;
        var deslocamento = g.PixelOffsetMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(b, new Rectangle(x, y, 16, 16), 0, 0, 16, 16, GraphicsUnit.Pixel);
        g.InterpolationMode = interpolacao;
        g.PixelOffsetMode = deslocamento;
    }

    // Ícone ampliado sem borrar (para a tela Sobre)
    public static Bitmap Ampliar(Bitmap origem, int fator)
    {
        var grande = new Bitmap(16 * fator, 16 * fator);
        using var g = Graphics.FromImage(grande);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(origem, new Rectangle(0, 0, 16 * fator, 16 * fator), 0, 0, 16, 16, GraphicsUnit.Pixel);
        return grande;
    }

    // Ícone de reserva da janela (caso o do .exe não seja encontrado)
    public static Icon CriarIcone(Bitmap origem)
    {
        using var grande = Ampliar(origem, 2);
        return Icon.FromHandle(grande.GetHicon());
    }

    public static readonly Bitmap Pasta = Criar(new[]
    {
        "................",
        "................",
        "................",
        ".oooooo.........",
        ".oyyyyo.........",
        ".oooooooooooooo.",
        ".oYYYYYYYYYYYYo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyyyyyyo.",
        ".oooooooooooooo.",
        "................",
        "................"
    });

    public static readonly Bitmap PastaMais = Criar(new[]
    {
        "................",
        "................",
        "................",
        ".oooooo.........",
        ".oyyyyo.........",
        ".oooooooooooooo.",
        ".oYYYYYYYYYYYYo.",
        ".oYyyyyyyyyyyyo.",
        ".oYyyyyyyywwwwo.",
        ".oYyyyyyyywGGwo.",
        ".oYyyyyyywwGGwww",
        ".oYyyyyyywGGGGGw",
        ".oYyyyyyywGGGGGw",
        ".oooooooowwGGwww",
        "..........wGGw..",
        "..........wwww.."
    });

    public static readonly Bitmap Documento = Criar(new[]
    {
        "................",
        "...kkkkkkkk.....",
        "...kwwwwwwkl....",
        "...kwwwwwwkkk...",
        "...kwwwwwwwwk...",
        "...kwwwwwwwwk...",
        "...kwnnnnnnwk...",
        "...kwwwwwwwwk...",
        "...kwnnnnnnwk...",
        "...kwwwwwwwwk...",
        "...kwnnnnnnwk...",
        "...kwwwwwwwwk...",
        "...kwnnnnnnwk...",
        "...kwwwwwwwwk...",
        "...kkkkkkkkkk...",
        "................"
    });

    public static readonly Bitmap Calculadora = Criar(new[]
    {
        "................",
        "..kkkkkkkkkkkk..",
        "..kllllllllllk..",
        "..klkkkkkkkklk..",
        "..klkGGGpppklk..",
        "..klkkkkkkkklk..",
        "..kllllllllllk..",
        "..klwwlwwlwwlk..",
        "..klwwlwwlwwlk..",
        "..kllllllllllk..",
        "..klwwlwwlrrlk..",
        "..klwwlwwlrrlk..",
        "..kllllllllllk..",
        "..klgglggllllk..",
        "..kkkkkkkkkkkk..",
        "................"
    });

    public static readonly Bitmap Lixeira = Criar(new[]
    {
        "................",
        "......kkkk......",
        "...kggggggggk...",
        "...kkkkkkkkkk...",
        "....kllllllk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....klglglgk....",
        "....kllllllk....",
        "....kkkkkkkk....",
        "................"
    });

    public static readonly Bitmap XVermelho = Criar(new[]
    {
        "................",
        "................",
        "..rr........rr..",
        "...rr......rr...",
        "....rr....rr....",
        ".....rr..rr.....",
        "......rrrr......",
        ".......rr.......",
        ".......rr.......",
        "......rrrr......",
        ".....rr..rr.....",
        "....rr....rr....",
        "...rr......rr...",
        "..rr........rr..",
        "................",
        "................"
    });

    public static readonly Bitmap Informacao = Criar(new[]
    {
        "................",
        "....nnnnnnnn....",
        "...nnbbbbbbnn...",
        "..nnbbbwwbbbnn..",
        ".nnbbbbwwbbbbnn.",
        ".nbbbbbbbbbbbbn.",
        ".nbbbbwwwbbbbbn.",
        ".nbbbbbwwbbbbbn.",
        ".nbbbbbwwbbbbbn.",
        ".nbbbbbwwbbbbbn.",
        ".nbbbbbwwbbbbbn.",
        ".nnbbbwwwwbbbnn.",
        "..nnbbbbbbbbnn..",
        "...nnbbbbbbnn...",
        "....nnnnnnnn....",
        "................"
    });

    public static readonly Bitmap Engrenagem = Criar(new[]
    {
        "................",
        ".......kk.......",
        "...k...kk...k...",
        "..kwkkkwwkkklk..",
        "...kwwwwllllk...",
        "...kwwkkkkllk...",
        "...kwk....klk...",
        ".kkwwk....klgkk.",
        ".kkwlk....kggkk.",
        "...klk....kgk...",
        "...kllkkkkggk...",
        "...kllllggggk...",
        "..klkkkggkkkgk..",
        "...k...kk...k...",
        ".......kk.......",
        "................"
    });

    public static readonly Bitmap Instagram = Criar(new[]
    {
        "...kkkkkkkkkk...",
        ".kkmvvvvvvvvvkk.",
        ".kmmmmmmvvvvvvk.",
        "kmmmmmmmmmmwwvvk",
        "kmmmmmmmmmmwwmmk",
        "krrrmmwwwwmmmmmk",
        "krrrrwwwwwwmmmmk",
        "krrrwwrrrrwwmmmk",
        "krrrwwrrrrwwrrrk",
        "kaaawwrrrrwwrrrk",
        "kaaaawwwwwwrrrrk",
        "kaaaaawwwwaaarrk",
        "kyaaaaaaaaaaaaak",
        ".kyyyyaaaaaaaak.",
        ".kkyyyyyyyaaakk.",
        "...kkkkkkkkkk..."
    });

    public static readonly Bitmap Spotify = Criar(new[]
    {
        "................",
        "....kkkkkkkk....",
        "..kkqqqqqqqqkk..",
        ".kqqqqqqqqqqqqk.",
        ".kqqqqqqqqqqqqk.",
        "kqqqkkkkkkkkqqqk",
        "kqqkqqqqqqqqkqqk",
        "kqqqqqqqqqqqqqqk",
        "kqqqqkkkkkkqqqqk",
        "kqqqkqqqqqqkqqqk",
        "kqqqqqqqqqqqqqqk",
        ".kqqqqkkkkqqqqk.",
        ".kqqqkqqqqkqqqk.",
        "..kkqqqqqqqqkk..",
        "....kkkkkkkk....",
        "................"
    });

}
