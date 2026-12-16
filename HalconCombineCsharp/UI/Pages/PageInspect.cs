#nullable disable
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI.Pages
{
    /// <summary>在线检测页（对齐图1）：左运行控制+状态灯 / 中统计卡 / 右结果详情。</summary>
    public partial class PageInspect : UserControl
    {
        private VisionApp _app;
        private HWindowHost _source, _result;
        private bool _wired;

        public PageInspect()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (AppServices.App == null) return;
            if (_wired) return;
            _wired = true;

            _app = AppServices.App;
            _source = AppServices.Source;
            _result = AppServices.Result;

            Theme.Apply(this);   // 页面内部控件套深色，保证文字可读
            StyleCards();

            btnCon.Click += (s, ev) => _app.Inspection.StartContinuous();
            btnStop.Click += (s, ev) => _app.Inspection.Stop();
            btnTrig.Click += async (s, ev) => { var f = await Task.Run(() => _app.Inspection.StepOnce()); OnFrame(f); };

            _app.Inspection.FrameReady += OnFrame;
            RefreshStats();
            UpdateStateLamps(false);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_wired && _app != null) _app.Inspection.FrameReady -= OnFrame;
            base.OnHandleDestroyed(e);
        }

        private void StyleCards()
        {
            foreach (var c in new[] { cardTotal, cardOk, cardNg, cardYield }) c.BackColor = Theme.Card;
            lblCardTotalCap.ForeColor = Theme.SubText; lblCardOkCap.ForeColor = Theme.SubText;
            lblCardNgCap.ForeColor = Theme.SubText; lblCardYieldCap.ForeColor = Theme.SubText;
            lblCardTotalVal.ForeColor = Theme.Text;
            lblCardOkVal.ForeColor = Theme.Ok;
            lblCardNgVal.ForeColor = Theme.Ng;
            lblCardYieldVal.ForeColor = Theme.Accent;
            foreach (var l in new[] { lblDX, lblDY, lblDAngle, lblDMeasure, lblDCost }) l.ForeColor = Theme.Text;
        }

        private void UpdateStateLamps(bool trig)
        {
            bool cam = _app.Camera.IsConnected;
            lblStateCam.ForeColor = cam ? Theme.Ok : Theme.SubText;
            lblStatePlc.ForeColor = Theme.SubText;
            lblStateRobot.ForeColor = Theme.SubText;
            lblStateTrig.ForeColor = trig ? Theme.Accent : Theme.SubText;
        }

        private void OnFrame(InspectionFrame f)
        {
            if (IsDisposed || !IsHandleCreated) { f.Display?.Dispose(); return; }
            if (InvokeRequired) { BeginInvoke(new Action<InspectionFrame>(OnFrame), f); return; }

            if (f.Display != null)
            {
                string hudTop = $"配方 {(_app.Current?.RecipeName ?? "-")}  #{_app.Stats.Total}";
                string hudBottom = $"耗时 {f.CostMs} ms";
                if (f.Overlay != null)
                {
                    _source.ShowImageWithOverlay(f.Display, f.Overlay, "red", hudTop, hudBottom);
                    _result.ShowImageWithOverlay(f.Display, f.Overlay, "red", hudTop, hudBottom);
                    f.Overlay.Dispose();
                }
                else
                {
                    _source.ShowImage(f.Display, hudTop, hudBottom);
                    _result.ShowImage(f.Display, hudTop, hudBottom);
                }
                f.Display.Dispose();
            }
            else f.Overlay?.Dispose();

            RefreshStats();

            lblDX.Text = f.PoseValid ? $"坐标 X：{f.Col:F1}" : "坐标 X：-";
            lblDY.Text = f.PoseValid ? $"坐标 Y：{f.Row:F1}" : "坐标 Y：-";
            lblDAngle.Text = f.PoseValid ? $"角度：{f.Phi:F3} rad" : "角度：-";
            lblDMeasure.Text = f.MeasureValue.HasValue ? $"测量值：{f.MeasureValue.Value:F3}" : "测量值：-";
            lblDJudge.Text = "判定：" + (f.Ok ? "OK" : "NG");
            lblDJudge.ForeColor = f.Ok ? Theme.Ok : Theme.Ng;
            lblDCost.Text = $"耗时：{f.CostMs} ms";

            // 失败定位：优先指到具体失败节点
            var fail = f.Steps?.FirstOrDefault(x => x.Status == StepRunStatus.Fail || x.Status == StepRunStatus.JudgeNg);
            if (fail != null)
            {
                lblFailStep.Text = $"❌ 失败于 [{fail.DisplayName}]：{fail.Error}";
                lblFailStep.ForeColor = Theme.Ng;
            }
            else if (!f.Ok)
            {
                lblFailStep.Text = "❌ 判据未通过（无异常，检查测量/数量）";
                lblFailStep.ForeColor = Theme.Ng;
            }
            else
            {
                lblFailStep.Text = "✔ 流程全部通过";
                lblFailStep.ForeColor = Theme.Ok;
            }

            UpdateStateLamps(true);
        }

        private void RefreshStats()
        {
            var s = _app.Stats;
            lblCardTotalVal.Text = s.Total.ToString();
            lblCardOkVal.Text = s.Ok.ToString();
            lblCardNgVal.Text = s.Ng.ToString();
            lblCardYieldVal.Text = (s.Yield * 100).ToString("F1") + "%";
        }
    }
}
