using System;
using System.Windows.Forms;
using Lab5.Shapes;

namespace Lab5
{
    public partial class MyTable : Form
    {
        public event Action<int> RowSelected;
        public event Action<int> RowDeleted;

        public MyTable()
        {
            InitializeComponent();
            this.Text = "Object Table";
            SetupColumns();

            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            dataGridView1.KeyDown += DataGridView1_KeyDown;
        }

        private void SetupColumns()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("colName", "Name");
            dataGridView1.Columns.Add("colX1", "x1");
            dataGridView1.Columns.Add("colY1", "y1");
            dataGridView1.Columns.Add("colX2", "x2");
            dataGridView1.Columns.Add("colY2", "y2");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private int SelectedIndex =>
            dataGridView1.SelectedRows.Count > 0 ? dataGridView1.SelectedRows[0].Index : -1;

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            RowSelected?.Invoke(SelectedIndex);
        }

        private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete) return;
            e.Handled = true;

            int idx = SelectedIndex;
            if (idx < 0) return;

            RowDeleted?.Invoke(idx);
            dataGridView1.Rows.RemoveAt(idx);
        }

        public void AddRow(Shape shape)
        {
            if (shape == null) return;
            dataGridView1.Rows.Add(shape.ShapeName, shape.x1, shape.y1, shape.x2, shape.y2);

            dataGridView1.ClearSelection();
        }

        public void ClearTable()
        {
            dataGridView1.Rows.Clear();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            base.OnFormClosing(e);
        }
    }
}