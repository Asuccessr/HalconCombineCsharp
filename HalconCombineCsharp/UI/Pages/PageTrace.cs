#nullable disable
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.Infra;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI.Pages
{
    /// <summary>通讯与结果页（对齐图4）：结果列表 + 通讯映射 + 日志 + 操作。</summary>
    public partial class PageTrace : UserControl
    {
        private VisionApp _app;
        private bool _wired;

        public PageTrace()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (AppServices.App == null) return;   // 设计器/未装配时直接退出
            if (_wired) return;
            _wired = true;
            _app = AppServices.App;

            Theme.Apply(this);   // 页面内部控件套深色，保证文字可读

            InitGrid();
            lblCommState.ForeColor = Theme.SubText;

            btnExport.Click += (s, ev) => ExportCsv();
            btnExportLog.Click += (s, ev) => ExportLog();
            btnConnPlc.Click += (s, ev) => NotReady("PLC");
            btnConnRobot.Click += (s, ev) => NotReady("机器人");
            btnRefresh.Click += (s, ev) => RefreshHistory();
            btnClearRec.Click += (s, ev) => { _app.Inspection.ClearHistory(); RefreshHistory(); };
            btnStepTrace.Click += (s, ev) => ShowTraceForRow(dgvResults.CurrentRow?.Index ?? -1);
            dgvResults.CellDoubleClick += (s, ev) => ShowTraceForRow(ev.RowIndex);

            ColorMapping();
            Logger.OnLog += OnLog;
            RefreshHistory();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_wired) Logger.OnLog -= OnLog;
            base.OnHandleDestroyed(e);
        }

        private void InitGrid()
        {
            if (dgvResults.Columns.Count > 0) return;
            dgvResults.Columns.Add("time", "时间");
            dgvResults.Columns.Add("idx", "序号");
            dgvResults.Columns.Add("result", "判定");
            dgvResults.Columns.Add("cost", "耗时(ms)");
            dgvResults.Columns.Add("count", "数量");
            dgvResults.Columns.Add("measure", "测量值");
            dgvResults.Columns.Add("err", "错误");
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshHistory()
        {
            if (_app == null) return;
            dgvResults.Rows.Clear();
            var list = _app.Inspection.GetHistory();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var r = list[i];
                dgvResults.Rows.Insert(0,
                    r.Time.ToString("HH:mm:ss"), r.Index, r.Ok ? "OK" : "NG",
                    r.CostMs, r.Count, r.MeasureValue?.ToString("F3") ?? "-", r.Error ?? "");
                dgvResults.Rows[0].Tag = r;   // 记录原始结果，供流程诊断
            }
        }

        /// <summary>打开某条检测记录的"链路执行流程诊断"。</summary>
        private void ShowTraceForRow(int idx)
        {
            if (idx < 0 || idx >= dgvResults.Rows.Count) { MessageBox.Show("请先在列表中选择一条检测记录"); return; }
            var fr = dgvResults.Rows[idx].Tag as FrameRecord;
            if (fr == null) { MessageBox.Show("该记录没有流程信息"); return; }
            StepTraceDialog.Show(FindForm() ?? (IWin32Window)this,
                $"检测流程诊断 - {fr.Time:HH:mm:ss} {(fr.Ok ? "OK" : "NG")}", fr.Steps);
        }

        private void OnLog(string line)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) { BeginInvoke(new Action<string>(OnLog), line); return; }

            rtbLog.AppendText(line + Environment.NewLine);
            if (rtbLog.Lines.Length > 2000)
            {
                int cut = rtbLog.GetFirstCharIndexFromLine(rtbLog.Lines.Length - 2000);
                if (cut > 0) { rtbLog.Select(0, cut); rtbLog.SelectedText = ""; }
            }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.ScrollToCaret();
        }

        private void ColorMapping()
        {
            lblMapOk.ForeColor = Theme.Ok;
            lblMapNg.ForeColor = Theme.Ng;
            lblMapTrigger.ForeColor = Theme.SubText;
            lblMapDone.ForeColor = Theme.SubText;
            lblMapRx.ForeColor = Theme.SubText;
            lblMapRy.ForeColor = Theme.SubText;
            lblMapRa.ForeColor = Theme.SubText;
            lblCommState.ForeColor = Theme.SubText;
        }

        private void NotReady(string what)
        {
            MessageBox.Show($"{what} 通讯将在 M6 阶段接入（PLC S7/Modbus、KUKA TCP 握手状态机）。");
        }

        private void ExportCsv()
        {
            using (var dlg = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = $"inspection_{DateTime.Now:yyyyMMdd_HHmmss}.csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine("时间,序号,判定,耗时(ms),数量,测量值,错误,失败步骤");
                foreach (var r in _app.Inspection.GetHistory())
                {
                    var fail = r.Steps?.FirstOrDefault(x => x.Status == StepRunStatus.Fail);
                    var failTxt = fail == null ? "" : $"{fail.DisplayName}:{fail.Error}";
                    sb.AppendLine($"{r.Time:yyyy-MM-dd HH:mm:ss},{r.Index},{(r.Ok ? "OK" : "NG")},{r.CostMs},{r.Count},{(r.MeasureValue?.ToString("F3") ?? "")},\"{r.Error ?? ""}\",\"{failTxt}\"");
                }
                try { File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8); MessageBox.Show("导出成功"); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void ExportLog()
        {
            using (var dlg = new SaveFileDialog { Filter = "日志|*.log|文本|*.txt", FileName = $"log_{DateTime.Now:yyyyMMdd_HHmmss}.log" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try { File.WriteAllText(dlg.FileName, rtbLog.Text, Encoding.UTF8); MessageBox.Show("导出成功"); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
