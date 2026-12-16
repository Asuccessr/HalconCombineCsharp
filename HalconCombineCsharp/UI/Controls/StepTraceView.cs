#nullable disable
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HalconCombineCsharp.Algorithm;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>链路执行流程视图：每步 状态/序号/节点/耗时/摘要/错误，按状态着色。</summary>
    public class StepTraceView : UserControl
    {
        private readonly ListView _lv;

        public StepTraceView()
        {
            BackColor = Theme.Panel;
            _lv = new ListView
            {
                Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                GridLines = false, BorderStyle = BorderStyle.None,
                BackColor = Theme.Panel, ForeColor = Theme.Text, HideSelection = false
            };
            _lv.Columns.Add("状态", 60);
            _lv.Columns.Add("序号", 50);
            _lv.Columns.Add("节点", 130);
            _lv.Columns.Add("耗时(ms)", 76);
            _lv.Columns.Add("摘要", 170);
            _lv.Columns.Add("错误", 300);
            Controls.Add(_lv);
        }

        public void Bind(IList<StepRunInfo> steps)
        {
            _lv.BeginUpdate();
            _lv.Items.Clear();
            if (steps != null)
            {
                foreach (var s in steps)
                {
                    string icon = s.Status == StepRunStatus.Ok ? "● 成功"
                                : s.Status == StepRunStatus.Fail ? "● 失败"
                                : s.Status == StepRunStatus.JudgeNg ? "● 超差"
                                : s.Status == StepRunStatus.Skipped ? "● 跳过" : "● 未执行";
                    var it = new ListViewItem(icon);
                    it.SubItems.Add(s.Order.ToString());
                    it.SubItems.Add(s.DisplayName ?? s.NodeId ?? "");
                    it.SubItems.Add(s.CostMs > 0 ? s.CostMs.ToString() : "-");
                    it.SubItems.Add(s.Summary ?? "");
                    it.SubItems.Add(s.Error ?? "");
                    it.ForeColor = s.Status == StepRunStatus.Ok ? Theme.Ok
                                  : (s.Status == StepRunStatus.Fail || s.Status == StepRunStatus.JudgeNg) ? Theme.Ng
                                  : Theme.SubText;
                    _lv.Items.Add(it);
                }
            }
            _lv.EndUpdate();
        }
    }

    /// <summary>流程诊断弹窗：标题显示首个失败步骤，下方是完整流程。</summary>
    public static class StepTraceDialog
    {
        public static void Show(IWin32Window owner, string title, IList<StepRunInfo> steps)
        {
            var f = new Form
            {
                Text = title, Width = 860, Height = 460,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Theme.Bg, ForeColor = Theme.Text
            };

            string fail = null;
            if (steps != null)
                foreach (var s in steps)
                    if (s.Status == StepRunStatus.Fail || s.Status == StepRunStatus.JudgeNg)
                    { fail = $"{s.DisplayName}：{s.Error}"; break; }

            var header = new Label
            {
                Dock = DockStyle.Top, Height = 42,
                Text = fail == null ? "链路执行流程：未发现失败步骤" : "❌ 失败步骤：" + fail,
                ForeColor = fail == null ? Theme.Ok : Theme.Ng,
                Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            var view = new StepTraceView { Dock = DockStyle.Fill };
            view.Bind(steps);

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Theme.Bg };
            var btn = new Button
            {
                Text = "关闭", DialogResult = DialogResult.OK, Width = 90, Height = 32,
                Left = 380, Top = 8, FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Panel, ForeColor = Theme.Text
            };
            btn.FlatAppearance.BorderColor = Theme.Border;
            bottom.Controls.Add(btn);

            // 先加 Fill，再加 Top/Bottom（WinForms 停靠顺序）
            f.Controls.Add(view);
            f.Controls.Add(bottom);
            f.Controls.Add(header);
            f.AcceptButton = btn;
            f.ShowDialog(owner);
        }
    }
}
