using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text;
using Lab5.Shapes;

namespace Lab5
{
    public class MyEditor : IDisposable
    {
        private static MyEditor instance;

        private MyEditor() { }

        public static MyEditor GetInstance()
        {
            if (instance == null)
            {
                instance = new MyEditor();
            }
            return instance;
        }

        private const int MaxShapes = 109;
        private Shape[] pcshape = new Shape[MaxShapes];
        private int shapeCount = 0;
        private int selectedIndex = -1;

        private bool isDrawing = false;
        private int startX, startY;

        private Func<Shape> shapeFactory = () => new LineShape();

        private Shape current;

        private readonly Dictionary<string, Func<Shape>> registry =
            new Dictionary<string, Func<Shape>>();

        public event Action<Shape> ShapeAdded;

        public int ShapeCount => shapeCount;
        public bool IsDrawing => isDrawing;

        public Shape GetShape(int index)
        {
            return (index >= 0 && index < shapeCount) ? pcshape[index] : null;
        }

        public void SetShapeFactory(Func<Shape> factory)
        {
            if (factory != null) shapeFactory = factory;
        }

        public void RegisterShape(Func<Shape> factory)
        {
            if (factory == null) return;
            registry[factory().ShapeName] = factory;
        }


        public void SelectShape(int index)
        {
            selectedIndex = (index >= 0 && index < shapeCount) ? index : -1;
        }

        public void RemoveShape(int index)
        {
            if (index < 0 || index >= shapeCount) return;

            for (int i = index; i < shapeCount - 1; i++)
            {
                pcshape[i] = pcshape[i + 1];
            }
            pcshape[shapeCount - 1] = null;
            shapeCount--;
            selectedIndex = -1;
        }


        public void OnLBdown(int x, int y)
        {
            if (shapeCount >= MaxShapes) return;

            isDrawing = true;
            startX = x;
            startY = y;
            current = shapeFactory();
            current.Set(startX, startY, x, y);
        }

        public void OnMouseMove(int x, int y)
        {
            if (isDrawing)
            {
                current.Set(startX, startY, x, y);
            }
        }

        public void OnLBup(int x, int y)
        {
            if (!isDrawing) return;
            isDrawing = false;

            current.Set(startX, startY, x, y);
            pcshape[shapeCount] = current;
            shapeCount++;

            Shape added = current;
            current = null;
            ShapeAdded?.Invoke(added);
        }


        public void OnPaint(Graphics g)
        {
            for (int i = 0; i < shapeCount; i++)
            {
                pcshape[i]?.Show(g);
            }

            if (selectedIndex >= 0 && selectedIndex < shapeCount && pcshape[selectedIndex] != null)
            {
                using (Pen highlightPen = new Pen(Color.Red, 2))
                {
                    highlightPen.DashStyle = DashStyle.Dash;
                    pcshape[selectedIndex].ShowRubber(g, highlightPen);
                }
            }

            if (isDrawing && current != null)
            {
                using (Pen rubberPen = new Pen(Color.Black, 1))
                {
                    rubberPen.DashStyle = DashStyle.Dash;
                    current.ShowRubber(g, rubberPen);
                }
            }
        }


        public void SaveToCsv(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("Name;x1;y1;x2;y2");
                for (int i = 0; i < shapeCount; i++)
                {
                    Shape s = pcshape[i];
                    if (s != null)
                    {
                        writer.WriteLine($"{s.ShapeName};{s.x1};{s.y1};{s.x2};{s.y2}");
                    }
                }
            }
        }

        public int LoadFromCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            isDrawing = false;
            current = null;
            Array.Clear(pcshape, 0, pcshape.Length);
            shapeCount = 0;
            selectedIndex = -1;

            int loaded = 0;
            for (int i = 1; i < lines.Length && shapeCount < MaxShapes; i++)
            {
                string[] parts = lines[i].Split(';');
                if (parts.Length < 5) continue;

                if (!registry.TryGetValue(parts[0].Trim(), out Func<Shape> factory)) continue;

                if (!TryInt(parts[1], out int a) || !TryInt(parts[2], out int b) ||
                    !TryInt(parts[3], out int c) || !TryInt(parts[4], out int d)) continue;

                Shape s = factory();
                s.Set(a, b, c, d);
                pcshape[shapeCount++] = s;
                loaded++;

                ShapeAdded?.Invoke(s);
            }
            return loaded;
        }

        private static bool TryInt(string text, out int value)
        {
            return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        public void Dispose()
        {
            Array.Clear(pcshape, 0, pcshape.Length);
            shapeCount = 0;
            selectedIndex = -1;
            current = null;
            instance = null;
        }
    }
}