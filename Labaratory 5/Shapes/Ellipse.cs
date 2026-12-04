using System;
using System.Drawing;

namespace Lab5.Shapes
{
    public class EllipseShape : Shape
    {
        public override string ShapeName => "Ellipse";

        private void GetBounds(out int x, out int y, out int w, out int h)
        {
            x = Math.Min(x1, x2);
            y = Math.Min(y1, y2);
            w = Math.Abs(x2 - x1);
            h = Math.Abs(y2 - y1);
        }

        public override void Show(Graphics g)
        {
            GetBounds(out int x, out int y, out int w, out int h);
            g.FillEllipse(Brushes.LightBlue, x, y, w, h);
            g.DrawEllipse(Pens.Black, x, y, w, h);
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            GetBounds(out int x, out int y, out int w, out int h);
            g.DrawEllipse(pen, x, y, w, h);
        }
    }
}