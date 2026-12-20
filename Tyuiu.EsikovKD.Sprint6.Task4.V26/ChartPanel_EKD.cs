using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Tyuiu.EsikovKD.Sprint6.Task4.V26
{
    public class ChartPanel_EKD : Panel
    {
        public double[] ValuesX { get; set; }
        public double[] ValuesY { get; set; }
        public string TitleText { get; set; } = "";
        public string AxisXTitle { get; set; } = "";
        public string AxisYTitle { get; set; } = "";

        public ChartPanel_EKD()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        private static double NiceStep(double range, int count)
        {
            double raw = range / count;
            double pow = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double f = raw / pow;
            double nice = f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10;
            return nice * pow;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Font fontSmall = new Font("Segoe UI", 8F);
            Font fontTitle = new Font("Segoe UI", 9F);
            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;
            g.DrawString(TitleText, fontTitle, Brushes.Black, Width / 2f, 6, center);
            if (ValuesX == null || ValuesY == null || ValuesX.Length == 0)
            {
                return;
            }
            int left = 52;
            int right = 14;
            int top = 30;
            int bottom = 44;
            Rectangle plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
            double minX = ValuesX.Min();
            double maxX = ValuesX.Max();
            double minY = ValuesY.Min();
            double maxY = ValuesY.Max();
            if (maxX == minX) { maxX = minX + 1; }
            if (maxY == minY) { maxY = minY + 1; }
            double stepY = NiceStep(maxY - minY, 6);
            double stepX = Math.Max(1, Math.Round(NiceStep(maxX - minX, 8)));
            double yFrom = Math.Floor(minY / stepY) * stepY;
            double yTo = Math.Ceiling(maxY / stepY) * stepY;
            double xFrom = minX;
            double xTo = maxX;
            Func<double, float> px = x => (float)(plot.Left + (x - xFrom) / (xTo - xFrom) * plot.Width);
            Func<double, float> py = y => (float)(plot.Bottom - (y - yFrom) / (yTo - yFrom) * plot.Height);
            Pen gridPen = new Pen(Color.Black, 1);
            StringFormat right2 = new StringFormat();
            right2.Alignment = StringAlignment.Far;
            for (double y = yFrom; y <= yTo + stepY / 2; y += stepY)
            {
                float yy = py(y);
                g.DrawLine(gridPen, plot.Left, yy, plot.Right, yy);
                g.DrawString(Math.Round(y, 2).ToString(), fontSmall, Brushes.Black, plot.Left - 4, yy - 7, right2);
            }
            for (double x = xFrom; x <= xTo + 0.0001; x += stepX)
            {
                float xx = px(x);
                g.DrawLine(gridPen, xx, plot.Top, xx, plot.Bottom);
                g.DrawString(Math.Round(x, 2).ToString(), fontSmall, Brushes.Black, xx, plot.Bottom + 3, center);
            }
            g.DrawRectangle(gridPen, plot);
            g.DrawString(AxisXTitle, fontTitle, Brushes.Black, plot.Left + plot.Width / 2f, Height - 20, center);
            GraphicsState state = g.Save();
            g.TranslateTransform(12, plot.Top + plot.Height / 2f);
            g.RotateTransform(-90);
            g.DrawString(AxisYTitle, fontTitle, Brushes.Black, 0, 0, center);
            g.Restore(state);
            PointF[] points = new PointF[ValuesX.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new PointF(px(ValuesX[i]), py(ValuesY[i]));
            }
            Pen linePen = new Pen(Color.FromArgb(111, 168, 220), 2);
            if (points.Length > 1)
            {
                g.SetClip(plot);
                g.DrawCurve(linePen, points, 0.3f);
                g.ResetClip();
            }
            else
            {
                g.FillEllipse(Brushes.SteelBlue, points[0].X - 3, points[0].Y - 3, 6, 6);
            }
        }
    }
}
