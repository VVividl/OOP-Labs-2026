using System.Runtime.InteropServices;

namespace Object3
{
    public partial class Form1 : Form
    {
        private const int WM_COPYDATA = 0x004A;

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        private List<Point> points = new List<Point>();

        public Form1()
        {
            Text = "Object3 - Graph y = f(x)";
            Width = 560;
            Height = 420;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            StartPosition = FormStartPosition.Manual;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPYDATA)
            {
                COPYDATASTRUCT cds = (COPYDATASTRUCT)Marshal.PtrToStructure(m.LParam, typeof(COPYDATASTRUCT));
                string message = Marshal.PtrToStringUni(cds.lpData, cds.cbData / 2).TrimEnd('\0');

                if (message == "PLOT")
                {
                    LoadPointsFromClipboard();
                    Invalidate();
                }
                else if (message == "CLOSE")
                {
                    Close();
                }
            }
            base.WndProc(ref m);
        }

        private void LoadPointsFromClipboard()
        {
            points.Clear();
            if (!Clipboard.ContainsText()) return;

            string text = Clipboard.GetText();
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0].Trim(), out int x) &&
                    int.TryParse(parts[1].Trim(), out int y))
                {
                    points.Add(new Point(x, y));
                }
            }

            points = points.OrderBy(p => p.X).ToList();
        }

        private static double NiceStep(double range, int targetTicks)
        {
            double raw = range / targetTicks;
            double pow = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double f = raw / pow;
            double nice = f < 1.5 ? 1 : f < 3.5 ? 2 : f < 7.5 ? 5 : 10;
            return nice * pow;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (points.Count == 0)
            {
                g.DrawString("Waiting for data from clipboard...", Font, Brushes.Gray, 20, 20);
                return;
            }

            const int padLeft = 45;
            const int padRight = 30;
            const int padTop = 30;
            const int padBottom = 35;

            int plotW = ClientSize.Width - padLeft - padRight;
            int plotH = ClientSize.Height - padTop - padBottom;
            if (plotW <= 10 || plotH <= 10) return;

            double minX = points.Min(p => p.X);
            double maxX = points.Max(p => p.X);
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            if (minX == maxX) { minX -= 1; maxX += 1; }
            if (minY == maxY) { minY -= 1; maxY += 1; }

            Func<double, float> px = x => (float)(padLeft + (x - minX) / (maxX - minX) * plotW);
            Func<double, float> py = y => (float)(padTop + plotH - (y - minY) / (maxY - minY) * plotH);

            float x0 = (minX <= 0 && maxX >= 0) ? px(0) : padLeft;
            float y0 = (minY <= 0 && maxY >= 0) ? py(0) : padTop + plotH;

            double stepX = NiceStep(maxX - minX, 8);
            double stepY = NiceStep(maxY - minY, 8);

            using (Font labelFont = new Font("Segoe UI", 8.5f))
            using (Pen gridPen = new Pen(Color.LightGray, 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
            using (Pen axisPen = new Pen(Color.Black, 1.5f))
            using (StringFormat sfX = new StringFormat { Alignment = StringAlignment.Center })
            using (StringFormat sfY = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                for (double vx = Math.Ceiling(minX / stepX) * stepX; vx <= maxX + 1e-9; vx += stepX)
                {
                    float sx = px(vx);
                    g.DrawLine(gridPen, sx, padTop, sx, padTop + plotH);
                    g.DrawLine(axisPen, sx, y0 - 3, sx, y0 + 3);
                    if (Math.Abs(vx) < 1e-9 && x0 == sx) continue;
                    float ly = (y0 + 20 > padTop + plotH + padBottom) ? y0 - 20 : y0 + 5;
                    g.DrawString(vx.ToString("0.##"), labelFont, Brushes.Black, sx, ly, sfX);
                }

                for (double vy = Math.Ceiling(minY / stepY) * stepY; vy <= maxY + 1e-9; vy += stepY)
                {
                    float sy = py(vy);
                    g.DrawLine(gridPen, padLeft, sy, padLeft + plotW, sy);
                    g.DrawLine(axisPen, x0 - 3, sy, x0 + 3, sy);
                    if (Math.Abs(vy) < 1e-9 && y0 == sy) continue;
                    g.DrawString(vy.ToString("0.##"), labelFont, Brushes.Black, x0 - 5, sy, sfY);
                }

                g.DrawLine(axisPen, padLeft, y0, padLeft + plotW, y0);
                g.DrawLine(axisPen, x0, padTop, x0, padTop + plotH);

                using (Brush b = new SolidBrush(Color.Black))
                {
                    g.FillPolygon(b, new[] {
                        new PointF(padLeft + plotW + 8, y0),
                        new PointF(padLeft + plotW, y0 - 4),
                        new PointF(padLeft + plotW, y0 + 4) });
                    g.FillPolygon(b, new[] {
                        new PointF(x0, padTop - 8),
                        new PointF(x0 - 4, padTop),
                        new PointF(x0 + 4, padTop) });
                    g.DrawString("x", labelFont, b, padLeft + plotW + 8, y0 + 2);
                    g.DrawString("y", labelFont, b, x0 + 6, padTop - 20);
                }

                if (minX <= 0 && maxX >= 0 && minY <= 0 && maxY >= 0)
                    g.DrawString("0", labelFont, Brushes.Black, x0 - 14, y0 + 2);
            }

            PointF[] screenPoints = points.Select(p => new PointF(px(p.X), py(p.Y))).ToArray();

            if (screenPoints.Length > 1)
            {
                using (Pen linePen = new Pen(Color.HotPink, 2f))
                {
                    g.DrawLines(linePen, screenPoints);
                }
            }

            foreach (PointF pt in screenPoints)
            {
                g.FillEllipse(Brushes.DeepPink, pt.X - 3.5f, pt.Y - 3.5f, 7, 7);
            }
        }
    }
}
