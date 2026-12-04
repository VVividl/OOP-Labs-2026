using System.Drawing;

namespace Lab5.Shapes
{
    public class LineShape : Shape
    {
        public override string ShapeName => "Line";

        public override void Show(Graphics g)
        {
            g.DrawLine(Pens.Black, x1, y1, x2, y2);
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            g.DrawLine(pen, x1, y1, x2, y2);
        }
    }
}