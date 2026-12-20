using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Tyuiu.EsikovKD.Sprint6.Task5.V23
{
    public class BarChartPanel_EKD : Panel
    {
        public double[] ValuesY { get; set; }
        public string TitleText { get; set; } = "";
        public string AxisXTitle { get; set; } = "";
        public string AxisYTitle { get; set; } = "";

        public BarChartPanel_EKD()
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
            StringFormat far = new StringFormat();
            far.Alignment = StringAlignment.Far;
            g.DrawString(TitleText, fontTitle, Brushes.Black, Width / 2f, 6, center);
            if (ValuesY == null || ValuesY.Length == 0)
            {
                return;
            }
            int left = 52;
            int right = 14;
            int top = 30;
            int bottom = 44;
            Rectangle plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
            double minY = Math.Min(0, ValuesY.Min());
            double maxY = Math.Max(0, ValuesY.Max());
            if (maxY == minY) { maxY = minY + 1; }
            double stepY = NiceStep(maxY - minY, 8);
            double yFrom = Math.Floor(minY / stepY) * stepY;
            double yTo = Math.Ceiling(maxY / stepY) * stepY;
            int n = ValuesY.Length;
            float slot = plot.Width / (float)n;
            Func<double, float> py = y => (float)(plot.Bottom - (y - yFrom) / (yTo - yFrom) * plot.Height);
            Pen gridPen = new Pen(Color.Black, 1);
            for (double y = yFrom; y <= yTo + stepY / 2; y += stepY)
            {
                float yy = py(y);
                g.DrawLine(gridPen, plot.Left, yy, plot.Right, yy);
                g.DrawString(Math.Round(y, 2).ToString(), fontSmall, Brushes.Black, plot.Left - 4, yy - 7, far);
            }
            int labelStep = Math.Max(1, (int)Math.Ceiling(n / 20.0));
            for (int i = 0; i <= n; i++)
            {
                float xx = plot.Left + i * slot;
                g.DrawLine(gridPen, xx, plot.Top, xx, plot.Bottom);
            }
            float zero = py(0);
            Brush barBrush = new SolidBrush(Color.FromArgb(0, 160, 0));
            for (int i = 0; i < n; i++)
            {
                float x1 = plot.Left + i * slot + slot * 0.15f;
                float w = slot * 0.7f;
                float yv = py(ValuesY[i]);
                float top2 = Math.Min(zero, yv);
                float h = Math.Abs(zero - yv);
                g.FillRectangle(barBrush, x1, top2, w, h);
                if ((i + 1) % labelStep == 0 || i == 0)
                {
                    g.DrawString((i + 1).ToString(), fontSmall, Brushes.Black, plot.Left + i * slot + slot / 2f, plot.Bottom + 3, center);
                }
            }
            g.DrawRectangle(gridPen, plot);
            g.DrawString(AxisXTitle, fontTitle, Brushes.Black, plot.Left + plot.Width / 2f, Height - 20, center);
            GraphicsState state = g.Save();
            g.TranslateTransform(12, plot.Top + plot.Height / 2f);
            g.RotateTransform(-90);
            g.DrawString(AxisYTitle, fontTitle, Brushes.Black, 0, 0, center);
            g.Restore(state);
        }
    }
}
