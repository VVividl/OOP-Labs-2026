using System;
using System.IO;
using System.Windows.Forms;
using Lab5.Shapes;

namespace Lab5
{
    public partial class Form1 : Form
    {
        private MyEditor editor;
        private MyTable tableWindow;
        private ToolStripMenuItem menuOpenCsv;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            menuFile.Text = "File";
            menuObjects.Text = "Objects";
            menuHelp.Text = "Help";
            menuPoint.Text = "Point";
            menuLine.Text = "Line";
            menuRect.Text = "Rectangle";
            menuEllipse.Text = "Ellipse";
            menuSaveCsv.Text = "Save CSV";
            tableToolStripMenuItem.Text = "Table";
            menuToggleTable.Text = "Show";

            Point.ToolTipText = "Point";
            Line.ToolTipText = "Line";
            Rectangle.ToolTipText = "Rectangle";
            Ellipse.ToolTipText = "Ellipse";
            LineWithCircles.ToolTipText = "Line with circles";
            Cube.ToolTipText = "Cube";

            menuOpenCsv = new ToolStripMenuItem("Open CSV");
            menuOpenCsv.Click += menuOpenCsv_Click;
            menuFile.DropDownItems.Insert(0, menuOpenCsv);

            editor = MyEditor.GetInstance();

            editor.RegisterShape(() => new PointShape());
            editor.RegisterShape(() => new LineShape());
            editor.RegisterShape(() => new RectShape());
            editor.RegisterShape(() => new EllipseShape());
            editor.RegisterShape(() => new LineOOShape());
            editor.RegisterShape(() => new CubeShape());

            SetShape(() => new LineShape());

            tableWindow = new MyTable();
            tableWindow.VisibleChanged += (s, e) =>
                menuToggleTable.Text = tableWindow.Visible ? "Hide" : "Show";

            editor.ShapeAdded += shape => tableWindow.AddRow(shape);

            tableWindow.RowSelected += idx =>
            {
                editor.SelectShape(idx);
                this.Invalidate();
            };

            tableWindow.RowDeleted += idx =>
            {
                editor.RemoveShape(idx);
                this.Invalidate();
            };
        }

        private void SetShape(Func<Shape> factory)
        {
            editor?.SetShapeFactory(factory);
            this.Text = "Lab 5 - Selected: " + factory().ShapeName;
        }

        private void menuPoint_Click(object sender, EventArgs e) { SetShape(() => new PointShape()); }
        private void menuLine_Click(object sender, EventArgs e) { SetShape(() => new LineShape()); }
        private void menuRect_Click(object sender, EventArgs e) { SetShape(() => new RectShape()); }
        private void menuEllipse_Click(object sender, EventArgs e) { SetShape(() => new EllipseShape()); }

        private void Point_Click(object sender, EventArgs e) { SetShape(() => new PointShape()); }
        private void Line_Click(object sender, EventArgs e) { SetShape(() => new LineShape()); }
        private void Rectangle_Click(object sender, EventArgs e) { SetShape(() => new RectShape()); }
        private void Ellipse_Click(object sender, EventArgs e) { SetShape(() => new EllipseShape()); }
        private void LineWithCircles_Click(object sender, EventArgs e) { SetShape(() => new LineOOShape()); }
        private void Cube_Click(object sender, EventArgs e) { SetShape(() => new CubeShape()); }

        private void menuToggleTable_Click(object sender, EventArgs e)
        {
            if (tableWindow.Visible)
            {
                tableWindow.Hide();
            }
            else
            {
                tableWindow.Show(this);
            }
        }

        private void menuSaveCsv_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.FileName = "shapes.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    editor?.SaveToCsv(sfd.FileName);
                    MessageBox.Show("Saved successfully!", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void menuOpenCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    tableWindow.ClearTable();
                    int count = editor.LoadFromCsv(ofd.FileName);
                    this.Invalidate();
                    MessageBox.Show($"Loaded objects: {count}", "Open", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Cannot read the file: " + ex.Message, "Open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            editor?.OnLBdown(e.X, e.Y);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (editor == null || !editor.IsDrawing) return;
            editor.OnMouseMove(e.X, e.Y);
            this.Invalidate();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            editor?.OnLBup(e.X, e.Y);
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            editor?.OnPaint(e.Graphics);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (tableWindow != null && !tableWindow.IsDisposed)
            {
                tableWindow.Dispose();
            }

            editor?.Dispose();
            editor = null;
            base.OnFormClosed(e);
        }
    }
}