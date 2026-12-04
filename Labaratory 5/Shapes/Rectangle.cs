using System;
using System.Drawing;

namespace Lab5.Shapes
{
    public class RectShape : Shape
    {
        public override string ShapeName => "Rectangle";

        private void GetBounds(out int x, out int y, out int w, out int h)
        {
            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);
            x = x1 - rx;
            y = y1 - ry;
            w = 2 * rx;
            h = 2 * ry;
        }

        public override void Show(Graphics g)
        {
            GetBounds(out int x, out int y, out int w, out int h);
            g.DrawRectangle(Pens.Black, x, y, w, h);
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            GetBounds(out int x, out int y, out int w, out int h);
            g.DrawRectangle(pen, x, y, w, h);
        }
    }
}