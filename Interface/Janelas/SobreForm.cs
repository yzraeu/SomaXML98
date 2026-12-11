using System.Drawing;
using System.Windows.Forms;
using SomaXml98.Nucleo;

namespace SomaXml98;

// Tela "Sobre"
class SobreForm : JanelaClassica
{
    // Botão 3D com o ícone pequeno e o nome da rede social
    static Button BotaoRede(string texto, Bitmap icone, int x, int y) => new()
    {
        Text = texto,
        Image = icone,
        ImageAlign = ContentAlignment.MiddleCenter,
        TextAlign = ContentAlignment.MiddleCenter,
        TextImageRelation = TextImageRelation.ImageBeforeText,
        Location = new Point(x, y),
        Size = new Size(112, 28),
        FlatStyle = FlatStyle.Standard,
        Cursor = Cursors.Hand
    };

    public SobreForm() : base("Sobre o " + Info.Nome)
    {
        ClientSize = new Size(432, 470);

        var figura = new PictureBox
        {
            Image = Icones.Ampliar(Icones.Calculadora, 2),
            Location = new Point(16, 14),
            Size = new Size(32, 32)
        };
        var nome = new Label
        {
            Text = Info.Nome,
            Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(58, 10)
        };
        var versao = new Label { Text = "Versão " + Info.Versao, AutoSize = true, Location = new Point(60, 34) };
        var descricao = new Label
        {
            Text = "Consolida o valor de notas fiscais eletrônicas (NF-e) a partir de arquivos XML, organizado por pasta.",
            AutoSize = false,
            Location = new Point(16, 62),
            Size = new Size(396, 32)
        };
        var credito = new Label
        {
            Text = Info.Credito,
            Font = Cl.FonteNegrito,
            AutoSize = false,
            Location = new Point(16, 98),
            Size = new Size(396, 32)
        };

        var redes = new GroupBox { Text = "Redes sociais", Location = new Point(16, 134), Size = new Size(396, 58) };
        var instagram = BotaoRede("Instagram", Icones.Instagram, 12, 20);
        var spotify = BotaoRede("Spotify", Icones.Spotify, 132, 20);
        instagram.Click += (_, _) => AbrirLink(Info.Instagram);
        spotify.Click += (_, _) => AbrirLink(Info.Spotify);
        redes.Controls.Add(instagram);
        redes.Controls.Add(spotify);

        var historicoRotulo = new Label { Text = "Histórico de versões:", AutoSize = true, Location = new Point(16, 202) };
        var historico = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White,
            Text = Info.Historico,
            Location = new Point(16, 220),
            Size = new Size(396, 182)
        };

        var ok = new Button { Text = "OK", Size = new Size(88, 26), Location = new Point(324, 412), FlatStyle = FlatStyle.Standard };
        ok.Click += (_, _) => Close();
        AcceptButton = ok;

        Conteudo.Controls.Add(figura);
        Conteudo.Controls.Add(nome);
        Conteudo.Controls.Add(versao);
        Conteudo.Controls.Add(descricao);
        Conteudo.Controls.Add(credito);
        Conteudo.Controls.Add(redes);
        Conteudo.Controls.Add(historicoRotulo);
        Conteudo.Controls.Add(historico);
        Conteudo.Controls.Add(ok);
    }
}
