using System.Drawing;

namespace Lab5.Shapes
{
    public class LineOOShape : Shape
    {
        public override string ShapeName => "Line with circles";

        private const int R = 10;

        private readonly LineShape line = new LineShape();
        private readonly EllipseShape circle1 = new EllipseShape();
        private readonly EllipseShape circle2 = new EllipseShape();

        public override void Show(Graphics g)
        {
            line.Set(x1, y1, x2, y2);
            line.Show(g);

            circle1.Set(x1 - R, y1 - R, x1 + R, y1 + R);
            circle1.Show(g);

            circle2.Set(x2 - R, y2 - R, x2 + R, y2 + R);
            circle2.Show(g);
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            line.Set(x1, y1, x2, y2);
            line.ShowRubber(g, pen);

            circle1.Set(x1 - R, y1 - R, x1 + R, y1 + R);
            circle1.ShowRubber(g, pen);

            circle2.Set(x2 - R, y2 - R, x2 + R, y2 + R);
            circle2.ShowRubber(g, pen);
        }
    }
}