using System.Drawing;
using System.Drawing.Drawing2D;

namespace WinFormsApp1
{
    internal class Line
    {
        Graphics gl;
        Point beg, end;
        public Color clr = Color.Black;
        public Color fonclr = Color.White;
        public int w = 1;
        public DashStyle dashStyle = DashStyle.Solid;
        public LineCap startCap = LineCap.Flat;
        public LineCap endCap = LineCap.Flat;

        public Line(Graphics g) { gl = g; }

        public void Draw(int x1, int y1, int x2, int y2)
        {
            beg = new Point(x1, y1);
            end = new Point(x2, y2);
            using (Pen pen = new Pen(clr, w))
            {
                pen.DashStyle = dashStyle;
                pen.StartCap = startCap;
                pen.EndCap = endCap;
                gl.DrawLine(pen, beg, end);
            }
        }

        public void Hide(int x1, int y1, int x2, int y2)
        {
            using (Pen pen = new Pen(fonclr, w))
            {
                pen.DashStyle = dashStyle;
                pen.StartCap = startCap;
                pen.EndCap = endCap;
                gl.DrawLine(pen, x1, y1, x2, y2);
            }
        }
    }
}