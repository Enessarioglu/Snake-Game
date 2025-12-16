using System;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGamee
{
    public partial class Form2 : Form
    {
        //private int hardnes;
        public Form2(int Wcell,int HCell)
        {
            InitializeComponent();

            game2 = new SnakeGame(Wcell, HCell);
            screen = new Screen(panel1, 40, game2);
        }

        SnakeGame game2;
        Screen screen;

        private void Form2_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            panel1.Left = (this.Width - panel1.Width) / 2;
            panel1.Top = (this.Height - panel1.Height) / 2;
            panel1.Invalidate();
            label6.Text = (trackBar1.Maximum - trackBar1.Value + 1).ToString();
            button2.Left = (this.Width - button2.Width) -20; ;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left) changeDir(game2, 2);
            if (keyData == Keys.Right) changeDir(game2, 0);
            if (keyData == Keys.Up) changeDir(game2, 3);
            if (keyData == Keys.Down) changeDir(game2, 1);
            if (checkBox1.Checked)
            {
                game2.step(game2.direction);
                panel1.Invalidate();
            }

            return true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            screen.drawAll(e);
        }

        private void changeDir(SnakeGame _game, int direction)
        {
            if (Math.Abs(_game.direction - direction) == 2) return;
            _game.direction = direction;
        }
        int rekor = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            game2.step(game2.direction);
            panel1.Invalidate();
            if (rekor < game2.bodyCnt)
            {
                rekor = game2.bodyCnt;
                label4.Text = rekor.ToString();
            }
            if (game2.bodyCnt == 5) screen.newBrushTail(Color.Yellow);
            if (game2.bodyCnt == 5) screen.newBrushTail(Color.AntiqueWhite);
            if (game2.bodyCnt == 10) screen.newBrushTail(Color.Aqua);
            if (game2.bodyCnt == 15) screen.newBrushTail(Color.Azure);
            label2.Text = game2.bodyCnt.ToString();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            timer1.Interval = trackBar1.Value;
            label6.Text = (trackBar1.Maximum - trackBar1.Value + 1).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Durdur")
            {
                button1.Text = "Başlat";
                button1.BackColor = Color.Green;
                timer1.Stop();
            } else
            {
                button1.Text = "Durdur";
                button1.BackColor = Color.Red;
                timer1.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                timer1.Stop();
            }
            else timer1.Start();
        }
    }
}
