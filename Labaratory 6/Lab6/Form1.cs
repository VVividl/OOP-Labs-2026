using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Lab6
{
    public partial class Form1 : Form
    {
        private const int WM_COPYDATA = 0x004A;
        private const string Obj2Title = "Object2 - Data Generator";
        private const string Obj3Title = "Object3 - Graph y = f(x)";

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, ref COPYDATASTRUCT lParam);

        [DllImport("user32.dll")]
        private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        private Label statusLabel;

        public Form1()
        {
            InitializeComponent();
            Text = "Lab6 - Manager";
            Width = 420;
            Height = 200;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(40, 40);

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem workItem = new ToolStripMenuItem("Work");
            ToolStripMenuItem runItem = new ToolStripMenuItem("Run with parameters...");
            runItem.Click += RunItem_Click;
            workItem.DropDownItems.Add(runItem);
            menu.Items.Add(workItem);

            MainMenuStrip = menu;
            Controls.Add(menu);

            statusLabel = new Label
            {
                Text = "Select in upper menu: Work -> Run with parameters",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10f)
            };
            Controls.Add(statusLabel);
            statusLabel.BringToFront();

            FormClosing += (s, e) =>
            {
                SendTextToWindow(Obj2Title, "CLOSE");
                SendTextToWindow(Obj3Title, "CLOSE");
            };
        }

        private void RunItem_Click(object sender, EventArgs e)
        {
            using (var dlg = new ParamsDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                IntPtr hObj2 = EnsureProcessRunning("Object2", Obj2Title);
                IntPtr hObj3 = EnsureProcessRunning("Object3", Obj3Title);

                if (hObj2 == IntPtr.Zero || hObj3 == IntPtr.Zero)
                {
                    MessageBox.Show("Failed to launch or find Object2 / Object3.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MoveWindow(hObj2, 40, 260, 420, 360, true);
                MoveWindow(hObj3, 480, 40, 560, 580, true);

                string cmd = $"GENERATE;{dlg.NPoint};{dlg.XMin};{dlg.XMax};{dlg.YMin};{dlg.YMax}";
                SendTextToWindow(Obj2Title, cmd);
                statusLabel.Text = $"Generation request sent ({dlg.NPoint} points)...";
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPYDATA)
            {
                COPYDATASTRUCT cds = (COPYDATASTRUCT)Marshal.PtrToStructure(m.LParam, typeof(COPYDATASTRUCT));
                string message = Marshal.PtrToStringUni(cds.lpData, cds.cbData / 2).TrimEnd('\0');

                if (message == "DATA_READY")
                {
                    SendTextToWindow(Obj3Title, "PLOT");
                    statusLabel.Text = "Done! Data generated in Object2 and plotted in Object3.";
                }
            }
            base.WndProc(ref m);
        }

        private IntPtr EnsureProcessRunning(string projectName, string windowTitle)
        {
            IntPtr hWnd = FindWindow(null, windowTitle);
            if (hWnd != IntPtr.Zero) return hWnd;

            string exePath = FindExePath(projectName);
            if (exePath == null) return IntPtr.Zero;

            Process.Start(exePath);

            for (int i = 0; i < 40; i++)
            {
                Thread.Sleep(100);
                hWnd = FindWindow(null, windowTitle);
                if (hWnd != IntPtr.Zero) return hWnd;
            }
            return IntPtr.Zero;
        }

        private string FindExePath(string projectName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string direct = Path.Combine(baseDir, $"{projectName}.exe");
            if (File.Exists(direct)) return direct;

            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 5 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, projectName, "bin", "Debug", "net9.0-windows", $"{projectName}.exe");
                if (File.Exists(candidate)) return candidate;

                candidate = Path.Combine(dir.FullName, projectName, "bin", "Debug", $"{projectName}.exe");
                if (File.Exists(candidate)) return candidate;

                dir = dir.Parent;
            }
            return null;
        }

        private void SendTextToWindow(string windowTitle, string text)
        {
            IntPtr hWnd = FindWindow(null, windowTitle);
            if (hWnd == IntPtr.Zero) return;

            byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
            IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
            try
            {
                Marshal.Copy(bytes, 0, buffer, bytes.Length);
                COPYDATASTRUCT cds = new COPYDATASTRUCT
                {
                    dwData = IntPtr.Zero,
                    cbData = bytes.Length,
                    lpData = buffer
                };
                SendMessage(hWnd, WM_COPYDATA, this.Handle, ref cds);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
    }

    public class ParamsDialog : Form
    {
        public int NPoint { get; private set; }
        public int XMin { get; private set; }
        public int XMax { get; private set; }
        public int YMin { get; private set; }
        public int YMax { get; private set; }

        private TextBox tbN, tbXMin, tbXMax, tbYMin, tbYMax;

        public ParamsDialog()
        {
            Text = "Generation Parameters";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(12);

            var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            tbN = AddRow(table, "Number of points (nPoint):", "12");
            tbXMin = AddRow(table, "xMin:", "-10");
            tbXMax = AddRow(table, "xMax:", "10");
            tbYMin = AddRow(table, "yMin:", "-20");
            tbYMax = AddRow(table, "yMax:", "20");

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
            var okBtn = new Button { Text = "Ok", AutoSize = true };
            var cancelBtn = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            okBtn.Click += OkBtn_Click;
            buttons.Controls.Add(cancelBtn);
            buttons.Controls.Add(okBtn);

            AcceptButton = okBtn;
            CancelButton = cancelBtn;

            table.Controls.Add(buttons, 0, 5);
            table.SetColumnSpan(buttons, 2);
            Controls.Add(table);
        }

        private TextBox AddRow(TableLayoutPanel table, string labelText, string defaultVal)
        {
            int row = table.RowCount++;
            table.Controls.Add(new Label { Text = labelText, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 12, 6) }, 0, row);
            var tb = new TextBox { Text = defaultVal, Width = 100, Margin = new Padding(0, 4, 0, 4) };
            table.Controls.Add(tb, 1, row);
            return tb;
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbN.Text, out int n) || n <= 0 ||
                !int.TryParse(tbXMin.Text, out int xmin) ||
                !int.TryParse(tbXMax.Text, out int xmax) || xmin >= xmax ||
                !int.TryParse(tbYMin.Text, out int ymin) ||
                !int.TryParse(tbYMax.Text, out int ymax) || ymin >= ymax)
            {
                MessageBox.Show("Please check the values: nPoint > 0, xMin < xMax, yMin < yMax.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NPoint = n;
            XMin = xmin;
            XMax = xmax;
            YMin = ymin;
            YMax = ymax;
            DialogResult = DialogResult.OK;
        }
    }
}