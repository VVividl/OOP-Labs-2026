using System;
using System.Drawing;

namespace Lab5.Shapes
{
    public class CubeShape : Shape
    {
        public override string ShapeName => "Cube";

        private readonly RectShape frontFace = new RectShape();
        private readonly RectShape backFace = new RectShape();
        private readonly LineShape edge = new LineShape();

        private void Layout(out int rx, out int ry, out int dx, out int dy)
        {
            rx = Math.Abs(x2 - x1);
            ry = Math.Abs(y2 - y1);
            dx = rx / 2;
            dy = -ry / 2;
        }

        public override void Show(Graphics g)
        {
            Layout(out int rx, out int ry, out int dx, out int dy);

            frontFace.Set(x1, y1, x2, y2);
            frontFace.Show(g);

            backFace.Set(x1 + dx, y1 + dy, x2 + dx, y2 + dy);
            backFace.Show(g);

            int[] cx = { x1 - rx, x1 + rx, x1 + rx, x1 - rx };
            int[] cy = { y1 - ry, y1 - ry, y1 + ry, y1 + ry };
            for (int i = 0; i < 4; i++)
            {
                edge.Set(cx[i], cy[i], cx[i] + dx, cy[i] + dy);
                edge.Show(g);
            }
        }

        public override void ShowRubber(Graphics g, Pen pen)
        {
            Layout(out int rx, out int ry, out int dx, out int dy);

            frontFace.Set(x1, y1, x2, y2);
            frontFace.ShowRubber(g, pen);

            backFace.Set(x1 + dx, y1 + dy, x2 + dx, y2 + dy);
            backFace.ShowRubber(g, pen);

            int[] cx = { x1 - rx, x1 + rx, x1 + rx, x1 - rx };
            int[] cy = { y1 - ry, y1 - ry, y1 + ry, y1 + ry };
            for (int i = 0; i < 4; i++)
            {
                edge.Set(cx[i], cy[i], cx[i] + dx, cy[i] + dy);
                edge.ShowRubber(g, pen);
            }
        }
    }
}