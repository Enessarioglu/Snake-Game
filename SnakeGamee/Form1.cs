using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace SnakeGamee
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SnakeGame gameDecor;
        Screen screenDeco;

        private void Form1_Load(object sender, EventArgs e)
        {

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            gameDecor = new SnakeGame(18, 10);
            screenDeco = new Screen(panel1Decor, 44, gameDecor);
            screenDeco.newBrushApple(Color.Black);
            button1.Left = (this.Width - button1.Width) - 20; ;
            button1.Top = 10;

        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                gameDecor.step(1);
                panel1Decor.Invalidate();
            }
            if (e.KeyCode == Keys.Up)
            {
                gameDecor.step(3);
                panel1Decor.Invalidate();
            }
            if (e.KeyCode == Keys.Left)
            {
                gameDecor.step(2);
                panel1Decor.Invalidate();
            }
            if (e.KeyCode == Keys.Right)
            {
                gameDecor.step(0);
                panel1Decor.Invalidate();
            }
            if (e.KeyCode == Keys.K)
            {
                DecoTimer.Enabled = false;
                screenDeco.newBrushTail(Color.AliceBlue);
                panel1Decor.Invalidate();
            }

        }

        private void panel1Decor_Paint(object sender, PaintEventArgs e)
        {
            screenDeco.drawAll(e);
        }

        private void DecoTimer_Tick(object sender, EventArgs e)
        {
            gameDecor.step(0, true);
            panel1Decor.Invalidate();
        }
        int hCell = 15;
        int wCell = 15;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked) return;
            hCell = 10;
            wCell = 10;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            numericUpDown1.Visible = false;
            numericUpDown2.Visible = false;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox2.Checked) return;
            hCell = 15;
            wCell = 15;
            checkBox1.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            numericUpDown1.Visible = false;
            numericUpDown2.Visible = false;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox3.Checked) return;
            hCell = 20;
            wCell = 20;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox4.Checked = false;
            numericUpDown1.Visible = false;
            numericUpDown2.Visible = false;
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox4.Checked)
            {
                numericUpDown1.Visible = false;
                numericUpDown2.Visible = false;
                return;
            }
            numericUpDown1.Visible = true;
            numericUpDown2.Visible = true;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            //this.Close();
            Form2 gamePage = new Form2(wCell,hCell);
            gamePage.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            wCell = (int)numericUpDown1.Value;
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            hCell = (int)numericUpDown2.Value;
        }
    }
}
class SnakeGame
{
    public int _WCell { get; set; }
    public int _HCell { get; set; }
    int[] cells;
    //1 == body
    //2 == apple
    public Queue<int> body { get; set; }
    public int headPos { get; set; }
    public int applePos { get; set; }
    int max;
    public int bodyCnt { get; set; }
    //directions
    //0 right 1 down 2 left 3 up
    int[] directions;
    public int direction { get; set; }
    int[] dirs;
    public SnakeGame(int WCellCnt, int HCellCnt)
    {
        _WCell = WCellCnt; _HCell = HCellCnt;
        max = _WCell * _HCell;
        directions = new int[] { 1, _WCell, -1, -_WCell };
        dirs = new int[]{ -_WCell,1,_WCell,-1,-_WCell,1};
        restart();
        printTable();
    }
    public bool[] getState()
    {
        bool[] res = new bool[11];
        int j = 0;
        //for (int i = -1; i < 2; i++) res[i + 1] = getDanger(headPos + directions[(this.direction)]);
        int left = (direction + 3) % 4;
        int front = direction;
        int right = (direction + 1) % 4;
        res[0] = getDanger(left);
        res[1] = getDanger(front);
        res[2] = getDanger(right);
        res[direction + 3] = true;
        res[7] = isAppleCloser(left);
        res[8] = isAppleCloser(front);
        res[9] = isAppleCloser(right);
        res[10] = isAppleCloser((front + 2) % 4);


        //MessageBox.Show(res[7].ToString() + res[8].ToString() + res[9].ToString() + res[10].ToString());
        return res;
    }
    Random random = new Random();
    public void restart()
    {
        direction = random.Next(0, 3);
        body = new Queue<int>();
        cells = new int[max];
        headPos = random.Next(0, max);
        cells[headPos] = 1;
        makeApple();
        body.Enqueue(headPos);
        bodyCnt = 1;
        //Console.WriteLine("Restarted");

    }
    public int step(int direction, bool eaten = false)
    {
        int newPos = headPos + directions[direction];
        if (newPos >= max // bottom boundary check
        || (newPos < 0) //up boundary check
        || (direction == 0 && headPos % _WCell == _WCell - 1) //righ boundary check
        || (direction == 2 && headPos % _WCell == 0) //left boundary check
        || cells[newPos] == 1 //body check
        )
        {
            //Console.WriteLine("out of boundry, Game Over");
            restart();
            return -10;
        }

        headPos = newPos;
        cells[headPos] = 1;
        body.Enqueue(headPos);
        if (newPos == applePos || eaten)
        {
            bodyCnt++;
            //Console.WriteLine("appleEaten");
            if (bodyCnt == max)
            {
                MessageBox.Show("Kazandin", "Aferin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                restart();
                //Console.WriteLine("Wonnn!");
                return 50;
            }

            makeApple();

            return 1;
        }
        else
        {
            cells[body.Dequeue()] = 0;
            return 5;
        }


    }
    private void makeApple()
    {
        applePos = random.Next(0, max);
        while (cells[applePos] == 1) applePos = random.Next(0, max);
        cells[applePos] = 2;
    }
    public void printTable()
    {
        int j = 0;
        for (int i = 0; i < max; i++)
        {
            Console.Write(cells[i] + "  ");
            j++;
            if (j >= _WCell)
            {
                Console.WriteLine();
                j = 0;
            }
        }
        Console.WriteLine("Body Count = " + bodyCnt);
    }

    private bool isAppleCloser(int dir)
    {
        int x = headPos % _WCell;
        int y = headPos / _WCell;
        int appleX = applePos % _WCell;
        int appleY = applePos / _WCell;
        int newPos = headPos + directions[dir];
        int newX = newPos % _WCell;
        int newY = newPos / _WCell;
        if (Math.Abs(x - appleX) > Math.Abs(appleX - newX)) return true;
        if (Math.Abs(y - appleY) > Math.Abs(appleY - newY)) return true;
        return false;
    }
    private bool getDanger(int dir)
    {
        int x = headPos % _WCell;
        int y = headPos / _WCell;
        int newPos = headPos + directions[dir];
        int newX = newPos % _WCell; 
        int newY = newPos / _WCell;
        if (Math.Abs(x - newX) > 1) return true;//right left 
        if (newPos < 0) return true;//up
        if (newPos >= max) return true;//bottom
        if (cells[newPos] == 1) return true;//tail
        return false;
    }
}

class Screen
{
    public Color appleColor = Color.Red;
    public Color tailColor = Color.Yellow;
    public Color headColor = Color.GhostWhite;
    Brush appleBrush;
    Brush tailBrush;
    Brush headBrush;
    //0 apple 1 tail 2 head
    public void newBrushApple(Color color)
    {
        appleBrush = new SolidBrush(color);
    }
    public void newBrushTail(Color color)
    {
        tailBrush = new SolidBrush(color);
    }
    public void newBrushHead(Color color)
    {
        headBrush = new SolidBrush(color);
    }
    private void drawBorder(PaintEventArgs e)
    {
        using (Pen pen = new Pen(Color.Gold))
        {
            e.Graphics.DrawLine(pen, 0, 0, Scwidth, 0); //up line
            e.Graphics.DrawLine(pen, 0, 0, 0, Scheight); //left line
            e.Graphics.DrawLine(pen, Scwidth, 0, Scwidth, Scheight); //right line
            e.Graphics.DrawLine(pen, Scwidth, Scheight, 0, Scheight); //bottom line
        }
    }
    private void drawSquare(PaintEventArgs e, Brush brush, int x, int y, int margin = 2)
    {

        //MessageBox.Show(x.ToString() + " " + y.ToString() + " " + cellsize.ToString());
        e.Graphics.FillRectangle(brush, x * CellSize + margin, y * CellSize + margin, CellSize - margin * 2, CellSize - margin * 2);
    }
    private void drawTails(PaintEventArgs e)
    {

        int prevx = -2;
        int prevy = -2;
        foreach (var pos in game.body)
        {
            int x = pos % WCnt;
            int y = pos / WCnt;
            int xStart = x * CellSize + TailMargin;
            int yStart = y * CellSize + TailMargin;
            int height = CellSize;
            int width = CellSize;
            if (x + 1 == prevx)
            {
                width += width;
            } //previous one was right
            else if (x - 1 == prevx)
            {
                xStart = prevx * CellSize + TailMargin;
                width += width;
            } //previous one was left
            else if (y + 1 == prevy)
            {
                height += height;
            } //previous one was below
            else if (y - 1 == prevy)
            {
                yStart = prevy * CellSize + TailMargin;
                height += height;
                //MessageBox.Show("3");
            } //previous one was up
              //MessageBox.Show(x.ToString() + " " + y.ToString() + " " + cellSize.ToString());
            e.Graphics.FillRectangle(tailBrush, xStart, yStart, width - TailMargin * 2, height - TailMargin * 2);
            prevx = x;
            prevy = y;
        }

    }

    public void drawAll(PaintEventArgs e)
    {
        drawSquare(e, appleBrush, game.applePos % WCnt, game.applePos / WCnt, AppleMargin);
        drawTails(e);
        drawSquare(e, headBrush, game.headPos % WCnt, game.headPos / WCnt, HeadMargin);

        drawBorder(e);
    }
    public int Scwidth { get; set; }
    public int Scheight { get; set; }
    public int HeadMargin { get; set; }
    public int TailMargin { get; set; }
    public int AppleMargin { get; set; }
    public int CellSize { get; set; }
    public int WCnt { get; set; }
    public SnakeGame game { get; }
    public Screen(Panel panel, int cell_size, SnakeGame Sgame, int headMargin = 2, int tailMargin = 4, int appleMargin = 2)
    {
        game = Sgame;
        WCnt = Sgame._WCell;
        CellSize = cell_size;
        Scwidth = WCnt * cell_size;
        Scheight = game._HCell * cell_size;
        HeadMargin = headMargin;
        TailMargin = tailMargin;
        AppleMargin = appleMargin;
        newBrushApple(appleColor);
        newBrushTail(tailColor);
        newBrushHead(headColor);
        typeof(Panel).InvokeMember("DoubleBuffered",
System.Reflection.BindingFlags.SetProperty |
System.Reflection.BindingFlags.Instance |
System.Reflection.BindingFlags.NonPublic,
null, panel, new object[] { true });////removes flashing

        panel.Width = Scwidth + 2;//+2 for right border
        panel.Height = Scheight + 2;//+2 for bottom border
    }
}
public class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                      ControlStyles.UserPaint |
                      ControlStyles.OptimizedDoubleBuffer, true);
        this.UpdateStyles();
    }
}
