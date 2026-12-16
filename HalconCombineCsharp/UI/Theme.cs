#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace HalconCombineCsharp.UI
{
    /// <summary>深色工业主题（#1e2430 底 + #00b4d8 青蓝）+ 统一着色 + Tab 自绘。</summary>
    public static class Theme
    {
        public static readonly Color Bg = ColorTranslator.FromHtml("#1E2430");
        public static readonly Color Panel = ColorTranslator.FromHtml("#252C3A");
        public static readonly Color Card = ColorTranslator.FromHtml("#2B3444");
        public static readonly Color Border = ColorTranslator.FromHtml("#333C4D");
        public static readonly Color Accent = ColorTranslator.FromHtml("#00B4D8");
        public static readonly Color Ok = ColorTranslator.FromHtml("#19BE6B");
        public static readonly Color Ng = ColorTranslator.FromHtml("#ED4014");
        public static readonly Color Text = ColorTranslator.FromHtml("#E5E8EC");
        public static readonly Color SubText = ColorTranslator.FromHtml("#8C93A3");

        public static Button Button(string text, Color? back = null)
        {
            return new Button
            {
                Text = text,
                BackColor = back ?? Panel,
                ForeColor = Text,
                FlatStyle = FlatStyle.Flat,
                Height = 34,
                Margin = new Padding(4)
            };
        }

        /// <summary>把 TabControl 设为深色自绘（选中页青蓝下划线）。</summary>
        public static void InitTabs(TabControl tabs)
        {
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.ItemSize = new Size(140, 34);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.Appearance = TabAppearance.Normal;
            tabs.DrawItem += (s, e) => DrawTab(tabs, e);
        }

        private static void DrawTab(TabControl tabs, DrawItemEventArgs e)
        {
            bool sel = tabs.SelectedIndex == e.Index;
            using (var b = new SolidBrush(sel ? Panel : Bg))
                e.Graphics.FillRectangle(b, e.Bounds);

            var font = new Font("Microsoft YaHei UI", 10f, sel ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, font, e.Bounds,
                sel ? Accent : SubText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (sel)
            {
                using (var pen = new Pen(Accent, 3))
                    e.Graphics.DrawLine(pen, e.Bounds.Left + 12, e.Bounds.Bottom - 2,
                                             e.Bounds.Right - 12, e.Bounds.Bottom - 2);
            }
        }

        /// <summary>递归给整窗体套深色皮肤。</summary>
        public static void Apply(Control root)
        {
            root.BackColor = Bg;
            ApplyRec(root);
        }

        private static void ApplyRec(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is GroupBox)
                {
                    c.BackColor = Panel; c.ForeColor = Accent;
                    ApplyRec(c);
                }
                else if (c is TableLayoutPanel || c is FlowLayoutPanel || c is Panel)
                {
                    c.BackColor = (parent is GroupBox || parent is Panel || parent is TableLayoutPanel) ? parent.BackColor : Bg;
                    ApplyRec(c);
                }
                else if (c is TabControl)
                {
                    ApplyRec(c);
                }
                else if (c is TabPage)
                {
                    c.BackColor = Bg; c.ForeColor = Text;
                    ApplyRec(c);
                }
                else if (c is UserControl uc)
                {
                    // 关键：页面(UserControl)本身不在上面的分支里，必须单独下钻，否则页面内部控件仍是默认黑字
                    uc.BackColor = Bg; uc.ForeColor = Text;
                    ApplyRec(uc);
                }
                else if (c is Label)
                {
                    if (c.ForeColor != Accent && c.ForeColor != Ok && c.ForeColor != Ng && c.ForeColor != Text)
                        c.ForeColor = SubText;
                }
                else if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat; b.BackColor = Panel; b.ForeColor = Text;
                    b.FlatAppearance.BorderColor = Border;
                    b.FlatAppearance.MouseOverBackColor = Border;
                }
                else if (c is DataGridView g)
                {
                    g.BackgroundColor = Panel; g.ForeColor = Text; g.GridColor = Border;
                    g.EnableHeadersVisualStyles = false;
                    g.ColumnHeadersDefaultCellStyle.BackColor = Card;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
                    g.DefaultCellStyle.BackColor = Panel;
                    g.DefaultCellStyle.ForeColor = Text;
                    g.DefaultCellStyle.SelectionBackColor = Accent;
                    g.DefaultCellStyle.SelectionForeColor = Bg;
                }
                else if (c is TextBox t)
                {
                    t.BackColor = Panel; t.ForeColor = Text; t.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is RichTextBox r)
                {
                    r.BackColor = Panel; r.ForeColor = SubText; r.BorderStyle = BorderStyle.None;
                }
                else if (c is ListView lv)
                {
                    lv.BackColor = Panel; lv.ForeColor = Text; lv.BorderStyle = BorderStyle.None;
                }
                else if (c is ListBox l)
                {
                    l.BackColor = Panel; l.ForeColor = Text; l.BorderStyle = BorderStyle.None;
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = Panel; cb.ForeColor = Text; cb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is NumericUpDown n)
                {
                    n.BackColor = Panel; n.ForeColor = Text;
                }
            }
        }
    }
}
