using System.Drawing;

namespace WinFormsApp1
{
    internal class EllipseShape
    {
        Graphics gl;
        PointF centre;
        int rx, ry;

        public Color clr = Color.Red;
        public Color fillclr = Color.Green;
        public Color fonclr = Color.White;
        public Color textclr = Color.Black;
        public int w = 1;
        public string text = "";
        public bool isFilled;

        public EllipseShape(Graphics g) { gl = g; }

        public void Draw(int px, int py, int rx, int ry)
        {
            centre = new PointF(px, py);
            this.rx = rx; this.ry = ry;

            using (Pen pen = new Pen(clr, w))
            using (SolidBrush brush = new SolidBrush(fillclr))
            {
                if (isFilled)
                    gl.FillEllipse(brush, centre.X - rx, centre.Y - ry, 2 * rx, 2 * ry);
                gl.DrawEllipse(pen, centre.X - rx, centre.Y - ry, 2 * rx, 2 * ry);
            }

            if (text != "")
            {
                using (Font fn = new Font("Arial", 14))
                using (SolidBrush tb = new SolidBrush(textclr))
                {
                    SizeF sz = gl.MeasureString(text, fn);
                    gl.DrawString(text, fn, tb, centre.X - sz.Width / 2, centre.Y - sz.Height / 2);
                }
            }
        }

        public void Hide()
        {
            if (rx == 0 && ry == 0) return;
            using (Pen pen = new Pen(fonclr, w))
            {
                if (isFilled)
                {
                    using (SolidBrush brush = new SolidBrush(fonclr))
                        gl.FillEllipse(brush, centre.X - rx, centre.Y - ry, 2 * rx, 2 * ry);
                }
                gl.DrawEllipse(pen, centre.X - rx, centre.Y - ry, 2 * rx, 2 * ry);
            }
        }

        public void Clear(Color bgColor)
        {
            using (SolidBrush brush = new SolidBrush(bgColor))
                gl.FillRectangle(brush, 0, 0, 1000, 1000);
        }
    }
}