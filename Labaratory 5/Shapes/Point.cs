using System.Drawing;

namespace Lab5.Shapes
{
    public class PointShape : Shape
    {
        public override string ShapeName => "Point";

        public override void Set(int sx, int sy, int ex, int ey)
        {
            x1 = x2 = ex;
            y1 = y2 = ey;
        }

        public override void Show(Graphics g)
        {
            g.FillEllipse(Brushes.Black, x1 - 2, y1 - 2, 4, 4);
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, x1 - 2, y1 - 2, 4, 4);
        }
    }
}