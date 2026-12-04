using System.Drawing;

namespace Lab5.Shapes
{
    public abstract class Shape
    {
        public virtual string ShapeName => "Shape";

        public int x1, y1, x2, y2;

        public virtual void Set(int sx, int sy, int ex, int ey)
        {
            x1 = sx; y1 = sy;
            x2 = ex; y2 = ey;
        }

        public abstract void Show(Graphics g);

        public abstract void ShowRubber(Graphics g, Pen pen);
    }
}