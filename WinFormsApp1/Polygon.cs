using System.Drawing;

namespace WinFormsApp1
{
    internal class Polygon
    {
        Graphics gl;
        public Color clr = Color.Blue;
        public Color fon = Color.LightBlue;
        public Color fonclr = Color.White;
        public int w = 1;
        public bool isFilled;

        PointF[] lastPoints;

        public Polygon(Graphics g) { gl = g; }

        public void Draw(int n, PointF[] pp)
        {
            lastPoints = pp;
            using (Pen pen = new Pen(clr, w))
            using (SolidBrush brush = new SolidBrush(fon))
            {
                if (isFilled) gl.FillPolygon(brush, pp);
                gl.DrawPolygon(pen, pp);
            }
        }

        public void Hide()
        {
            if (lastPoints == null) return;
            using (Pen pen = new Pen(fonclr, w))
            using (SolidBrush brush = new SolidBrush(fonclr))
            {
                if (isFilled) gl.FillPolygon(brush, lastPoints);
                gl.DrawPolygon(pen, lastPoints);
            }
        }

        // Правильный многоугольник
        public void DrawRegular(int cx, int cy, int radius, int corners)
        {
            PointF[] pp = new PointF[corners];
            for (int i = 0; i < corners; i++)
            {
                double angle = 2 * Math.PI * i / corners - Math.PI / 2;
                pp[i] = new PointF(
                    cx + (float)(radius * Math.Cos(angle)),
                    cy + (float)(radius * Math.Sin(angle))
                );
            }
            Draw(corners, pp);
        }

        // Звезда
        public void DrawStar(int cx, int cy, int R, int r, int points)
        {
            PointF[] pp = new PointF[points * 2];
            for (int i = 0; i < points * 2; i++)
            {
                double angle = Math.PI * i / points - Math.PI / 2;
                float rad = (i % 2 == 0) ? R : r;
                pp[i] = new PointF(
                    cx + (float)(rad * Math.Cos(angle)),
                    cy + (float)(rad * Math.Sin(angle))
                );
            }
            Draw(pp.Length, pp);
        }
    }
}