using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace POO
{
    class Apresentacao : Form
    {
        private PictureBox picCapa = new PictureBox();
        private Label lblDados = new Label();
        private Panel pnlLinha = new Panel();

        public Apresentacao()
        {
            this.Text = "Catálogo de Jogos";
            this.Size = new Size(600, 450);
            this.BackColor = Color.FromArgb(250, 250, 252);
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Linha vertical colorida para o design
            pnlLinha.Size = new Size(4, 150);
            pnlLinha.Location = new Point(275, 100);
            pnlLinha.BackColor = Color.LightGray;

            // Botões com cores suaves
            CriarBotao("Red Dead 2", 30, Color.Brown, () =>
                Exibir(new Jogo("Red Dead 2", "Faroeste / FPS", "Rockstar", 2018, "reddead2.jpg"), Color.Brown));

            CriarBotao("God of War", 150, Color.SteelBlue, () =>
                Exibir(new Jogo("God of War", "Ação / RPG", "Santa Monica", 2018, "Gow.jpg"), Color.SteelBlue));

            CriarBotao("GTA V", 270, Color.SeaGreen, () =>
                Exibir(new Jogo("GTA V", "Mundo Aberto", "Rockstar", 2013, "gta5.jpg"), Color.SeaGreen));

            picCapa.Location = new Point(40, 85);
            picCapa.Size = new Size(210, 280);
            picCapa.SizeMode = PictureBoxSizeMode.Zoom;
            picCapa.BackColor = Color.FromArgb(240, 240, 240);

            lblDados.Location = new Point(300, 100);
            lblDados.Size = new Size(250, 250);
            lblDados.ForeColor = Color.FromArgb(50, 50, 50);

            this.Controls.AddRange(new Control[] { picCapa, lblDados, pnlLinha });
        }

        private void CriarBotao(string txt, int x, Color cor, Action acao)
        {
            Button btn = new Button
            {
                Text = txt,
                Location = new Point(x, 25),
                Size = new Size(110, 35),
                FlatStyle = FlatStyle.Flat,
                ForeColor = cor,
                BackColor = Color.White
            };
            btn.FlatAppearance.BorderColor = cor;
            btn.Click += (s, e) => acao();
            this.Controls.Add(btn);
        }

        private void Exibir(Jogo jogo, Color corTema)
        {
            pnlLinha.BackColor = corTema;
            lblDados.Text = $"GÊNERO\n{jogo.Genero}\n\n" +
                            $"ESTÚDIO\n{jogo.Desenvolvedora}\n\n" +
                            $"ANO\n{jogo.Ano}";

            try
            {
                string caminho = Path.Combine(Application.StartupPath, "IMG", jogo.NomeImagem);
                picCapa.Image = File.Exists(caminho) ? Image.FromFile(caminho) : null;
            }
            catch { picCapa.Image = null; }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Apresentacao
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Apresentacao";
            this.Load += new System.EventHandler(this.Apresentacao_Load);
            this.ResumeLayout(false);

        }

        private void Apresentacao_Load(object sender, EventArgs e)
        {

        }
    }
}