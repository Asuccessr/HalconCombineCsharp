#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>节点参数调节弹窗：内嵌 ParamEditor，空间充足；改动触发 onChanged（通常用于防抖重跑）。</summary>
    public static class ParamDialog
    {
        public static void Show(IWin32Window owner, string title, object param, Action onChanged)
        {
            var f = new Form
            {
                Text = title,
                Width = 660, Height = 620,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.SizableToolWindow,
                MinimizeBox = false, MaximizeBox = false,
                BackColor = Theme.Bg, ForeColor = Theme.Text
            };

            var editor = ParamEditor.Build(param, onChanged);
            editor.Dock = DockStyle.Fill;

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Theme.Bg };
            var btn = new Button
            {
                Text = "关闭", DialogResult = DialogResult.OK,
                Width = 100, Height = 34, Left = 270, Top = 7,
                FlatStyle = FlatStyle.Flat, BackColor = Theme.Panel, ForeColor = Theme.Text
            };
            btn.FlatAppearance.BorderColor = Theme.Border;
            bottom.Controls.Add(btn);

            f.Controls.Add(editor);
            f.Controls.Add(bottom);
            f.AcceptButton = btn;
            f.CancelButton = btn;
            f.ShowDialog(owner);
        }
    }
}
