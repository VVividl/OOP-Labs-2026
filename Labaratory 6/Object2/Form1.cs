using System.Runtime.InteropServices;
using System.Text;

namespace Object2
{
    public partial class Form1 : Form
    {
        private const int WM_COPYDATA = 0x004A;
        private const string ManagerTitle = "Lab6 - Manager";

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

        private TextBox outputBox;
        private readonly Random random = new Random();

        public Form1()
        {
            Text = "Object2 - Data Generator";
            Width = 420;
            Height = 360;
            StartPosition = FormStartPosition.Manual;

            outputBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 10f)
            };
            Controls.Add(outputBox);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPYDATA)
            {
                COPYDATASTRUCT cds = (COPYDATASTRUCT)Marshal.PtrToStructure(m.LParam, typeof(COPYDATASTRUCT));
                string message = Marshal.PtrToStringUni(cds.lpData, cds.cbData / 2).TrimEnd('\0');

                if (message.StartsWith("GENERATE;"))
                {
                    HandleGenerate(message);
                }
                else if (message == "CLOSE")
                {
                    Close();
                }
            }
            base.WndProc(ref m);
        }

        private void HandleGenerate(string command)
        {
            string[] parts = command.Split(';');
            if (parts.Length != 6) return;

            int nPoint = int.Parse(parts[1]);
            int xMin = int.Parse(parts[2]);
            int xMax = int.Parse(parts[3]);
            int yMin = int.Parse(parts[4]);
            int yMax = int.Parse(parts[5]);

            StringBuilder displaySb = new StringBuilder();
            StringBuilder clipboardSb = new StringBuilder();

            displaySb.AppendLine($"Generated {nPoint} points:");
            displaySb.AppendLine($"X: [{xMin}; {xMax}], Y: [{yMin}; {yMax}]");
            displaySb.AppendLine("----------------------");

            for (int i = 0; i < nPoint; i++)
            {
                int x = random.Next(xMin, xMax + 1);
                int y = random.Next(yMin, yMax + 1);
                displaySb.AppendLine($"{i + 1,2}.  x = {x,5},  y = {y,5}");
                clipboardSb.AppendLine($"{x};{y}");
            }

            outputBox.Text = displaySb.ToString();

            try
            {
                Clipboard.SetDataObject(clipboardSb.ToString(), true, 5, 100);
            }
            catch (ExternalException)
            {
                MessageBox.Show("Failed to write to the clipboard.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SendTextToWindow(ManagerTitle, "DATA_READY");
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
}
