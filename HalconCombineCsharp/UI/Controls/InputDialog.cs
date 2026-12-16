#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>极简文本输入对话框（用于配方新建/另存为命名）。</summary>
    public static class InputDialog
    {
        public static string Show(string title, string def = "")
        {
            using (var f = new Form
            {
                Text = title,
                Width = 360,
                Height = 140,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                BackColor = Theme.Panel,
                ForeColor = Theme.Text
            })
            {
                var tb = new TextBox { Left = 12, Top = 14, Width = 320, Text = def };
                var ok = new Button { Text = "确定", DialogResult = DialogResult.OK, Left = 150, Top = 54, Width = 80 };
                var cancel = new Button { Text = "取消", DialogResult = DialogResult.Cancel, Left = 240, Top = 54, Width = 80 };
                f.Controls.AddRange(new Control[] { tb, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
            }
        }
    }
}
