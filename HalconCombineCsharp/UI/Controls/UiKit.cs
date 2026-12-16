#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>公共 UI 小工具：统一表格/按钮/卡片/指示灯样式，避免各页重复画。</summary>
    public static class UiKit
    {
        /// <summary>统一深色表格样式。</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.Dock = DockStyle.Fill; g.AllowUserToAddRows = false; g.ReadOnly = true;
            g.BackgroundColor = Theme.Panel; g.ForeColor = Theme.Text; g.GridColor = Theme.Border;
            g.RowHeadersVisible = false; g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Theme.Border;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
            g.DefaultCellStyle.BackColor = Theme.Panel;
            g.DefaultCellStyle.ForeColor = Theme.Text;
            g.DefaultCellStyle.SelectionBackColor = Theme.Accent;
        }

        /// <summary>深色扁平按钮。</summary>
        public static Button ActionButton(string text, Color? back, Action onClick, int width = 104)
        {
            var b = Theme.Button(text, back);
            b.Width = width;
            if (onClick != null) b.Click += (s, e) => onClick();
            return b;
        }

        /// <summary>分区标题（青蓝色，用于卡片/分组）。</summary>
        public static Control Header(string text)
        {
            return new Label
            {
                Text = text, ForeColor = Theme.Accent, Height = 24, Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold)
            };
        }

        /// <summary>状态指示灯（●），颜色由外部设置。</summary>
        public static Label Lamp()
        {
            return new Label { Text = "●", AutoSize = true, Font = new Font("Segoe UI", 10f), ForeColor = Theme.SubText };
        }

        /// <summary>一行"键：值"。</summary>
        public static Control KeyValue(string key, Label value)
        {
            var p = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = new Padding(0, 2, 0, 2) };
            p.Controls.Add(new Label { Text = key, ForeColor = Theme.SubText, AutoSize = true });
            p.Controls.Add(value);
            return p;
        }

        /// <summary>"● 名称"灯行。</summary>
        public static Control LampRow(string name, Label lamp)
        {
            var p = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = new Padding(0, 2, 0, 2) };
            p.Controls.Add(lamp);
            p.Controls.Add(new Label { Text = name, ForeColor = Theme.Text, AutoSize = true, Width = 70, Margin = new Padding(4, 0, 0, 0) });
            return p;
        }

        /// <summary>卡片：标题 + 内容（内容自动纵向堆叠）。放进 FlowLayoutPanel(TopDown) 使用。</summary>
        public static Control Card(string title, params Control[] content)
        {
            var t = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, BackColor = Theme.Panel,
                Padding = new Padding(8), Margin = new Padding(0, 0, 0, 8)
            };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(new Label
            {
                Text = title, ForeColor = Theme.Accent, Dock = DockStyle.Fill,
                Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold)
            }, 0, 0);

            var body = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            body.Controls.AddRange(content);
            t.Controls.Add(body, 0, 1);
            return t;
        }
    }
}
