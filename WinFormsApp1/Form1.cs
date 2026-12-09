using System.Drawing.Drawing2D;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Graphics g;
        EllipseShape myEllipse;
        Polygon myPolygon;
        Line myLine;

        private void Form1_Load(object sender, EventArgs e) { }

        // ========== КНОПКА "НАЧАТЬ" ==========
        private void button1_Click(object sender, EventArgs e)
        {
            g = groupBox1.CreateGraphics();
            myEllipse = new EllipseShape(g);
            myPolygon = new Polygon(g);
            myLine = new Line(g);

            button1.Enabled = false;
        }

        // ========== КНОПКА "КОНТУР" (эллипс) ==========
        private void button2_Click(object sender, EventArgs e)
        {
            if (myEllipse == null) return;

            g.Clear(groupBox1.BackColor);

            myEllipse.clr = Color.Red;
            myEllipse.fillclr = Color.Green;
            myEllipse.fonclr = groupBox1.BackColor;
            myEllipse.w = 5;

            int cx = 0, cy = 0, rx = 0, ry = 0;
            if (textBox1.Text != "") cx = Convert.ToInt32(textBox1.Text);
            if (textBox2.Text != "") cy = Convert.ToInt32(textBox2.Text);
            if (textBox3.Text != "") rx = Convert.ToInt32(textBox3.Text);
            if (textBox4.Text != "") ry = Convert.ToInt32(textBox4.Text);

            myEllipse.isFilled = checkBox1.Checked;
            myEllipse.text = "Ekat";

            myEllipse.Draw(cx, cy, rx, ry);
        }

        // ========== КНОПКА "СТЕРЕТЬ" ==========
        private void button3_Click(object sender, EventArgs e)
        {
            if (myEllipse != null)
            {
                myEllipse.fonclr = groupBox1.BackColor;
                myEllipse.Hide();
            }
        }

        // ========== МНОГОУГОЛЬНИК (textBox6) ==========
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (g == null || myPolygon == null) return;

            g.Clear(groupBox1.BackColor);

            // Правильный парсинг: "50,50 150,50 100,150"
            string input = textBox6.Text.Replace(";", " ");
            string[] parts = input.Split(new[] { ' ', ',', '\t', '\n' },
                                         StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 6 || parts.Length % 2 != 0) return;

            int n = parts.Length / 2;
            PointF[] pp = new PointF[n];

            try
            {
                for (int i = 0; i < n; i++)
                {
                    pp[i] = new PointF(
                        Convert.ToSingle(parts[i * 2]),
                        Convert.ToSingle(parts[i * 2 + 1])
                    );
                }
            }
            catch { return; }

            myPolygon.clr = Color.Blue;
            myPolygon.fon = Color.LightBlue;
            myPolygon.fonclr = groupBox1.BackColor;
            myPolygon.w = 3;
            myPolygon.isFilled = checkBox1.Checked;

            myPolygon.Draw(n, pp);
        }

        // ========== ПРАВИЛЬНЫЙ МНОГОУГОЛЬНИК (кнопка) ==========
        private void buttonRegular_Click(object sender, EventArgs e)
        {
            if (g == null || myPolygon == null) return;
            g.Clear(groupBox1.BackColor);

            myPolygon.clr = Color.DarkGreen;
            myPolygon.fon = Color.LightGreen;
            myPolygon.fonclr = groupBox1.BackColor;
            myPolygon.w = 3;
            myPolygon.isFilled = checkBox1.Checked;

            // Центр в (200, 200), радиус 100, 6 сторон
            myPolygon.DrawRegular(200, 200, 100, 6);
        }

        // ========== ЗВЕЗДА (кнопка) ==========
        private void buttonStar_Click(object sender, EventArgs e)
        {
            if (g == null || myPolygon == null) return;
            g.Clear(groupBox1.BackColor);

            myPolygon.clr = Color.DarkOrange;
            myPolygon.fon = Color.Gold;
            myPolygon.fonclr = groupBox1.BackColor;
            myPolygon.w = 3;
            myPolygon.isFilled = checkBox1.Checked;

            // Внешний радиус 120, внутренний 50, 5 лучей
            myPolygon.DrawStar(300, 200, 120, 50, 5);
        }

        // ========== ЛИНИЯ (рисовать) ==========
        private void buttonLineDraw_Click(object sender, EventArgs e)
        {
            if (g == null || myLine == null) return;

            myLine.clr = Color.Black;
            myLine.w = 3;
            myLine.dashStyle = DashStyle.Solid;
            myLine.startCap = LineCap.Round;
            myLine.endCap = LineCap.ArrowAnchor;

            int x1 = Convert.ToInt32(textBoxX1.Text);
            int y1 = Convert.ToInt32(textBoxY1.Text);
            int x2 = Convert.ToInt32(textBoxX2.Text);
            int y2 = Convert.ToInt32(textBoxY2.Text);

            myLine.Draw(x1, y1, x2, y2);
        }

        // ========== ЛИНИЯ (стереть) ==========
        private void buttonLineHide_Click(object sender, EventArgs e)
        {
            if (myLine == null) return;
            myLine.fonclr = groupBox1.BackColor;

            int x1 = Convert.ToInt32(textBoxX1.Text);
            int y1 = Convert.ToInt32(textBoxY1.Text);
            int x2 = Convert.ToInt32(textBoxX2.Text);
            int y2 = Convert.ToInt32(textBoxY2.Text);

            myLine.Hide(x1, y1, x2, y2);
        }

        // Заглушки для событий, которые уже есть на форме
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
    }
}