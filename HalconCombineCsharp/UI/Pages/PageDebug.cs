#nullable disable
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Algorithm.Steps;
using HalconCombineCsharp.attrs;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.Devices;
using HalconCombineCsharp.Infra;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI.Pages
{
    /// <summary>
    /// 算法调试页（以当前配方链路为主轴）：
    /// 左 = 当前配方链路列表（选中节点调试）；右 = 该节点参数 + 调试运行到此处。
    /// 只保留少量"准备工具"（采集图像/训练模板/加载模板/绘制卡尺/写入配方/清空），不再有全量算子工具箱。
    /// </summary>
    public partial class PageDebug : UserControl
    {
        private VisionApp _app;
        private HWindowHost _source, _result;
        private VisionContext _ctx;        // 已采集的图像 + 手动卡尺位姿
        private bool _wired;

        private System.Windows.Forms.Timer _debounce;
        private Action _currentRerun;
        private int _currentChainIndex = -1;
        private bool _dialogOpening;

        // 仅用于训练/加载模板（写入模型文件），实际匹配由配方里的 ShapeMatch 节点负责
        private readonly StepShapeMatch _match = new StepShapeMatch();

        public PageDebug() { InitializeComponent(); }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (AppServices.App == null) return;
            if (_wired) return;
            _wired = true;

            _app = AppServices.App;
            _source = AppServices.Source;
            _result = AppServices.Result;

            Theme.Apply(this);
            lstChain.BackColor = Theme.Panel;
            lstChain.ForeColor = Theme.Text;

            _debounce = new System.Windows.Forms.Timer { Interval = 150 };
            _debounce.Tick += (s, ev) =>
            {
                _debounce.Stop();
                try { _currentRerun?.Invoke(); }
                catch (Exception ex) { Log("参数刷新失败：" + ex.Message); }
            };

            btnGrab.Click += (s, ev) => LoadImage();
            btnTrain.Click += (s, ev) => DoTrain();
            btnLoadModel.Click += (s, ev) => DoLoadModel();
            btnDrawCaliper.Click += (s, ev) => DoDrawCaliper();
            btnWriteRecipe.Click += (s, ev) => WriteBackToRecipe();
            btnClear.Click += (s, ev) => DoClear();

            cboTrigger.Items.AddRange(new object[] { "硬触发", "软触发" });
            cboTrigger.SelectedIndex = 0;
            cboTrigger.SelectedIndexChanged += (s, ev) =>
                _app.Camera.SetTriggerMode(cboTrigger.SelectedIndex == 0 ? TriggerMode.Hard : TriggerMode.Soft);
            trkExposure.ValueChanged += (s, ev) => { lblExposureVal.Text = trkExposure.Value.ToString(); _app.Camera.SetExposure(trkExposure.Value); };
            trkGain.ValueChanged += (s, ev) => { lblGainVal.Text = trkGain.Value.ToString(); _app.Camera.SetGain(trkGain.Value); };
            ConfigureCameraForDevice();

            lstChain.SelectedIndexChanged += (s, ev) =>
            {
                if (lstChain.SelectedIndices.Count > 0) SelectChainNode(lstChain.SelectedIndices[0], false);
            };
            // 点击节点行 → 直接弹出参数窗口
            lstChain.MouseClick += (s, ev) =>
            {
                var hit = lstChain.HitTest(ev.Location);
                if (hit.Item != null) SelectChainNode(hit.Item.Index, true);
            };
            btnDebugRun.Click += (s, ev) => DebugRunTo(_currentChainIndex);

            _app.RecipeChanged += UpdateModelStatus;
            _app.RecipeChanged += PopulateChain;
            UpdateModelStatus();
            EnsureChainColumns();
            PopulateChain();
            if (lstChain.Items.Count > 0) { lstChain.Items[0].Selected = true; SelectChainNode(0, false); }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _debounce?.Stop();
            if (_wired && _app != null)
            {
                _app.RecipeChanged -= UpdateModelStatus;
                _app.RecipeChanged -= PopulateChain;
            }
            _ctx?.Dispose();
            base.OnHandleDestroyed(e);
        }

        private void ConfigureCameraForDevice()
        {
            if (_app.Camera is FileCamera)
            {
                grpCamera.Text = "相机参数（离线图片模式·不可调）";
                trkExposure.Enabled = false;
                trkGain.Enabled = false;
                cboTrigger.Enabled = false;
            }
        }

        private void UpdateModelStatus()
        {
            if (IsDisposed || lblModelStatus == null) return;
            if (InvokeRequired) { BeginInvoke(new Action(UpdateModelStatus)); return; }
            if (_app == null) return;

            var abs = _app.GetShapeModelPath(out bool exists);
            if (abs == null) { lblModelStatus.Text = "模板：（配方无模板匹配节点）"; lblModelStatus.ForeColor = Theme.SubText; }
            else if (abs.Length == 0) { lblModelStatus.Text = "模板：未设置"; lblModelStatus.ForeColor = Theme.SubText; }
            else { lblModelStatus.Text = $"模板：{Path.GetFileName(abs)} {(exists ? "✔" : "✘ 缺失")}"; lblModelStatus.ForeColor = exists ? Theme.Ok : Theme.Ng; }
        }

        private bool EnsureCtx()
        {
            if (_ctx == null || _ctx.Image == null) { MessageBox.Show("请先点左侧「采集图像」"); return false; }
            return true;
        }

        private HObject BaseGray() => _ctx == null ? null : (_ctx.Get("gray") ?? _ctx.Image);

        // ---------------- 左侧：当前配方链路（多列：状态/序号/节点/输出键/参数摘要/启用） ----------------
        private void EnsureChainColumns()
        {
            if (lstChain.Columns.Count > 0) return;
            lstChain.Columns.Add("状态", 62);
            lstChain.Columns.Add("#", 34);
            lstChain.Columns.Add("节点", 110);
            lstChain.Columns.Add("输出键", 76);
            lstChain.Columns.Add("参数摘要", 240);
            lstChain.Columns.Add("启用", 46);
        }

        private void PopulateChain()
        {
            if (IsDisposed || lstChain == null) return;
            if (InvokeRequired) { BeginInvoke(new Action(PopulateChain)); return; }
            if (_app == null) return;

            EnsureChainColumns();
            int sel = lstChain.SelectedIndices.Count > 0 ? lstChain.SelectedIndices[0] : -1;
            lstChain.BeginUpdate();
            lstChain.Items.Clear();
            var chain = _app.Engine.Chain;
            for (int i = 0; i < chain.Count; i++)
            {
                var st = chain[i];
                var it = new ListViewItem("—");
                it.SubItems.Add((i + 1).ToString());
                it.SubItems.Add(st.DisplayName ?? st.NodeId ?? "");
                it.SubItems.Add(GetOutKey(st));
                it.SubItems.Add(SummarizeStep(st));
                it.SubItems.Add(st.IsEnabled ? "启用" : "禁用");
                it.Tag = i;
                it.ForeColor = st.IsEnabled ? Theme.Text : Theme.SubText;
                lstChain.Items.Add(it);
            }
            lstChain.EndUpdate();
            if (sel >= 0 && sel < lstChain.Items.Count) lstChain.Items[sel].Selected = true;
        }

        private void ApplyChainStatus(string[] status)
        {
            if (status == null) return;
            for (int i = 0; i < lstChain.Items.Count && i < status.Length; i++)
            {
                var it = lstChain.Items[i];
                var s = status[i] ?? "";
                it.SubItems[0].Text = s;
                it.ForeColor = s == "成功" ? Theme.Ok : (s == "失败" || s == "超差") ? Theme.Ng : Theme.SubText;
            }
        }

        private static string GetKey(IAlgorithmStep step, string propName, string def)
        {
            try
            {
                var p = step.GetType().GetProperty("P")?.GetValue(step);
                var v = p?.GetType().GetProperty(propName)?.GetValue(p) as string;
                return string.IsNullOrEmpty(v) ? def : v;
            }
            catch { return def; }
        }

        private static string GetOutKey(IAlgorithmStep step)
        {
            try
            {
                var p = step.GetType().GetProperty("P")?.GetValue(step);
                if (p == null) return "";
                var t = p.GetType();
                var v = (t.GetProperty("OutputRegion")?.GetValue(p) ?? t.GetProperty("OutputImage")?.GetValue(p)) as string;
                return v ?? "";
            }
            catch { return ""; }
        }

        private static string SummarizeStep(IAlgorithmStep step)
        {
            try
            {
                var p = step.GetType().GetProperty("P")?.GetValue(step);
                switch (p)
                {
                    case Threshold t: return $"{t.MinGray:F0}~{t.MaxGray:F0}";
                    case Feature f:
                        string s = $"{f.FeatureName} {f.Min:F0}~{f.Max:F0}";
                        if (!string.IsNullOrEmpty(f.Feature2Name))
                            s += $", {f.Feature2Name} {f.Feature2Min:F2}~{f.Feature2Max:F2}";
                        return s;
                    case ConnectionParam c: return $"{c.InputRegion}→{c.OutputRegion}";
                    case ReduceDomainParam rd: return $"{rd.InputImage}+{rd.InputRegion}→{rd.OutputImage}";
                    case DerivateGaussParam dg: return $"σ={dg.Sigma:F1} {dg.Component}";
                    case FillUpParam fu: return $"{fu.InputRegion}→{fu.OutputRegion}";
                    case DifferenceParam df: return $"{df.InputRegion1}-{df.InputRegion2}→{df.OutputRegion}";
                    case RegionCountJudgeParam rj: return $"{rj.InputRegion} [{rj.Lower:F0}~{rj.Upper:F0}]";
                    case BlobParam b: return $"area {b.AreaMin:F0}~{b.AreaMax:F0}";
                    case ShapeMatchParam sm: return $"score≥{sm.MinScore:F2}";
                    case MeasureParam mm: return $"σ={mm.Sigma:F1}";
                    default: return "";
                }
            }
            catch { return ""; }
        }

        private void SelectChainNode(int index, bool openDialog)
        {
            if (_app == null) return;
            var chain = _app.Engine.Chain;
            if (index < 0 || index >= chain.Count) return;
            _currentChainIndex = index;
            var st = chain[index];
            object p = st.GetType().GetProperty("P")?.GetValue(st);
            lblParamHeader.Text = $"节点参数：{st.DisplayName}（第 {index + 1} 步）";
            _currentRerun = () => DebugRunTo(index);
            BuildParamHint(p);
            if (openDialog && p != null) ShowChainParamDialog(st, p, index);
        }

        /// <summary>右侧给一句提示；真正的参数调节在点击节点弹出的窗口里。</summary>
        private void BuildParamHint(object p)
        {
            paramHost.Controls.Clear();
            paramHost.Controls.Add(new Label
            {
                Text = p == null ? "该节点无可编辑参数"
                                 : "点击左侧节点即可弹窗调节参数；改动后自动重跑本节点",
                ForeColor = Theme.SubText, AutoSize = true, Location = new Point(8, 10)
            });
        }

        private void ShowChainParamDialog(IAlgorithmStep st, object p, int index)
        {
            if (_dialogOpening) return;
            _dialogOpening = true;
            try
            {
                ParamDialog.Show(this.FindForm() ?? (IWin32Window)this,
                    $"节点参数：{st.DisplayName}（第 {index + 1} 步）", p,
                    () => { _debounce?.Stop(); _debounce?.Start(); });
            }
            finally { _dialogOpening = false; }
        }

        // ---------------- 调试运行到第 N 步 ----------------
        private void DebugRunTo(int index)
        {
            if (!EnsureCtx() || _app == null) return;
            var chain = _app.Engine.Chain;
            if (index < 0 || index >= chain.Count) { Log("请先在左侧链路列表选择节点"); return; }
            if (_app.Inspection.IsRunning) _app.Inspection.Stop();

            var runCtx = new VisionContext { Image = _ctx.Image.CopyObj(1, -1), Recipe = _app.Current, Calib = _app.Calib };
            // 手动卡尺位姿带入本次运行（供链里无匹配时的测量使用）
            if (_ctx.Pose != null && _ctx.Pose.Valid && _ctx.Pose.Source == PoseSource.FromManualCaliper)
            {
                runCtx.Pose.Row = _ctx.Pose.Row; runCtx.Pose.Col = _ctx.Pose.Col; runCtx.Pose.Phi = _ctx.Pose.Phi;
                runCtx.Pose.Len1 = _ctx.Pose.Len1; runCtx.Pose.Len2 = _ctx.Pose.Len2;
                runCtx.Pose.Source = PoseSource.FromManualCaliper; runCtx.Pose.Valid = true;
            }

            var status = new string[chain.Count];
            for (int j = 0; j < chain.Count; j++) status[j] = chain[j].IsEnabled ? "未执行" : "跳过";

            var swAll = Stopwatch.StartNew();
            string fail = null; int ran = 0;
            try
            {
                for (int i = 0; i <= index && i < chain.Count; i++)
                {
                    var st = chain[i];
                    if (!st.IsEnabled) continue;
                    try
                    {
                        st.Execute(runCtx); ran++;
                        status[i] = "成功";
                        if (runCtx.Results.TryGetValue(st.NodeId, out var rr) && rr.Measures.Any(m => !m.IsOk))
                            status[i] = "超差";
                    }
                    catch (Exception ex)
                    {
                        status[i] = "失败";
                        fail = $"第 {i + 1} 步 [{st.DisplayName}] 失败：{ex.Message}";
                        break;
                    }
                }
                swAll.Stop();
                var target = chain[index];
                if (fail != null) Log(fail);
                else if (!target.IsEnabled) Log($"节点 [{target.DisplayName}] 未启用");
                ShowNodeOutput(target, runCtx);
                ApplyChainStatus(status);
                lblCost.Text = $"耗时 {swAll.ElapsedMilliseconds} ms";
                lblCoord.Text = runCtx.Pose.Valid ? $"坐标 ({runCtx.Pose.Col:F0}, {runCtx.Pose.Row:F0})" : "坐标 -";
                Log($"调试运行到第 {index + 1} 步 [{target.DisplayName}]（执行 {ran} 步）");
            }
            catch (Exception ex) { Log("调试运行异常：" + ex.Message); Logger.Error("Debug", ex.Message, ex); }
            finally { runCtx.Dispose(); }
        }

        private void ShowNodeOutput(IAlgorithmStep step, VisionContext ctx)
        {
            var baseImg = ctx.Get("gray") ?? ctx.Image;
            switch (step.NodeId)
            {
                case "Gray": _result.ShowImage(ctx.Get("gray") ?? ctx.Image); break;
                case "Binarize":
                    _result.ShowWithOverlay(baseImg, ctx.Get(GetKey(step, "OutputRegion", "thRegions")), "red"); break;
                case "Connection":
                    _result.ShowWithOverlay(baseImg, ctx.Get(GetKey(step, "OutputRegion", "connections")), "red"); break;
                case "SelectShape":
                    _result.ShowWithOverlay(baseImg, ctx.Get(GetKey(step, "OutputRegion", "selectedRegions")), "green"); break;
                case "ReduceDomain":
                    _result.ShowImage(ctx.Get(GetKey(step, "OutputImage", "reducedImage")) ?? baseImg); break;
                case "DerivateGauss":
                    _result.ShowImage(ctx.Get(GetKey(step, "OutputImage", "derivGauss")) ?? baseImg); break;
                case "FillUp":
                case "Difference":
                    _result.ShowWithOverlay(baseImg, ctx.Get(GetKey(step, "OutputRegion", "")), "green"); break;
                case "RegionCountJudge":
                    _result.ShowWithOverlay(baseImg, ctx.Get(GetKey(step, "InputRegion", "defectRegions")), "red"); break;
                case "Morph": _result.ShowWithOverlay(baseImg, ctx.Get("regionOpening"), "green"); break;
                case "Align": _result.ShowWithOverlay(ctx.Get("affineImage"), ctx.Get("affineRegion"), "red"); break;
                case "Crop": _result.ShowImage(ctx.Get("cropImage") ?? baseImg); break;
                case "BlobAnalyze":
                    _result.ShowWithOverlay(baseImg, ctx.Get("blobOkRegion"), "green");
                    if (ctx.Pose.Valid) _result.DrawCross(ctx.Pose.Row, ctx.Pose.Col, true, 15);
                    break;
                case "ShapeMatch":
                    {
                        double l1 = 0, l2 = 0;
                        var pp = step.GetType().GetProperty("P")?.GetValue(step);
                        if (pp != null)
                        {
                            if (pp.GetType().GetProperty("TplLen1")?.GetValue(pp) is double d1) l1 = d1;
                            if (pp.GetType().GetProperty("TplLen2")?.GetValue(pp) is double d2) l2 = d2;
                        }
                        if (ctx.Pose.Valid && l1 > 0)
                        {
                            HOperatorSet.GenRectangle2ContourXld(out HObject box, ctx.Pose.Row, ctx.Pose.Col, ctx.Pose.Phi, l1, l2);
                            _result.ShowWithOverlay(baseImg, box, "yellow");
                            box.Dispose();
                        }
                        else
                        {
                            _result.ShowImage(baseImg);
                            if (ctx.Pose.Valid) _result.DrawCross(ctx.Pose.Row, ctx.Pose.Col, true);
                        }
                        break;
                    }
                case "Measure": _result.ShowWithOverlay(baseImg, ctx.Get("caliperContour"), "blue"); break;
                case "CalibTransform":
                    _result.ShowImage(baseImg);
                    if (ctx.Pose.Valid) _result.DrawCross(ctx.Pose.Row, ctx.Pose.Col, true);
                    break;
                default: _result.ShowImage(baseImg); break;
            }
        }

        // ---------------- 工具 / 准备 ----------------
        private void LoadImage()
        {
            using (var dlg = new OpenFileDialog { Filter = "图像|*.bmp;*.jpg;*.png;*.tif;*.jpeg" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                _ctx?.Dispose();
                _ctx = new VisionContext { Image = new HImage(dlg.FileName) };
                _source.ShowImage(_ctx.Image);
                _result.ShowImage(_ctx.Image);
                if (_app.Camera is FileCamera fc) { fc.SourcePath = dlg.FileName; fc.Open(""); }
                Log($"已加载图像：{Path.GetFileName(dlg.FileName)}");
            }
        }

        private void DoTrain()
        {
            if (!EnsureCtx()) return;
            DrawRoi((row, col, phi, l1, l2) =>
            {
                try
                {
                    var savePath = Path.Combine(AppPaths.ModelDir, "manual_shape.shm");
                    _match.Train(_ctx.Image, row, col, phi, l1, l2, savePath);
                    SyncModelToRecipe(savePath);
                    Log($"模板训练完成：{savePath}");
                }
                catch (Exception ex) { Log("训练异常：" + ex.Message); }
            });
        }

        private void DoLoadModel()
        {
            using (var dlg = new OpenFileDialog { Filter = "Shape 模板|*.shm|所有文件|*.*", InitialDirectory = AppPaths.ModelDir })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try { _match.LoadModel(dlg.FileName); SyncModelToRecipe(dlg.FileName); Log("模板已加载：" + Path.GetFileName(dlg.FileName)); }
                catch (Exception ex) { Log("加载模板失败：" + ex.Message); }
            }
        }

        private void DoDrawCaliper()
        {
            if (!EnsureCtx()) return;
            DrawRoi((row, col, phi, l1, l2) =>
            {
                if (l1.TupleLength() == 0 || l2.TupleLength() == 0 || l1[0].D < 1 || l2[0].D < 1)
                { Log("卡尺 ROI 太小，请重新绘制"); return; }
                _ctx.Pose = new PoseResult
                {
                    Row = row[0].D, Col = col[0].D, Phi = phi[0].D,
                    Len1 = l1[0].D, Len2 = l2[0].D,
                    Source = PoseSource.FromManualCaliper, Valid = true
                };
                lblCoord.Text = $"坐标 ({_ctx.Pose.Col:F0}, {_ctx.Pose.Row:F0})";
                Log($"卡尺就绪：中心=({row[0].D:F1},{col[0].D:F1})，Len1={l1[0].D:F1}，Len2={l2[0].D:F1}");
            });
        }

        private void DoClear()
        {
            if (_ctx == null) { _result.Clear(); return; }
            _result.ShowImage(BaseGray());
            Log("已清空绘制");
        }

        private void WriteBackToRecipe()
        {
            int n = _app.SaveChainParams();
            Log(n > 0 ? $"✔ 已写入当前配方，更新 {n} 个节点参数" : "写入配方失败：未加载配方或无节点");
            // 配方重建后重新绑定当前节点参数（避免绑到旧实例）
            PopulateChain();
            if (_currentChainIndex >= 0) SelectChainNode(_currentChainIndex, false);
            UpdateModelStatus();
        }

        private void SyncModelToRecipe(string path)
        {
            string store = path ?? "";
            var bd = AppContext.BaseDirectory;
            if (!string.IsNullOrEmpty(bd) && store.StartsWith(bd, StringComparison.OrdinalIgnoreCase))
                store = store.Substring(bd.Length).Replace('\\', '/');

            if (_app.SetShapeModelPath(store, out var msg)) Log($"✔ {msg}（模板={store}）");
            else Log("模板同步到配方失败：" + msg);
            UpdateModelStatus();
        }

        // ---------------- 公共辅助 ----------------
        private void DrawRoi(Action<HTuple, HTuple, HTuple, HTuple, HTuple> onDone)
        {
            if (_ctx == null || _ctx.Image == null) { MessageBox.Show("请先采集图像"); return; }
            HTuple wnd = _source.Window;
            Task.Run(() =>
            {
                HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), l1 = new HTuple(), l2 = new HTuple();
                try { HOperatorSet.DrawRectangle2(wnd, out row, out col, out phi, out l1, out l2); }
                catch (Exception ex) { SafeInvoke(() => Log("绘制已取消：" + ex.Message)); return; }
                SafeInvoke(() => onDone(row, col, phi, l1, l2));
            });
        }

        private void SafeInvoke(Action a)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke(a); else a();
        }

        private void Log(string msg)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) { BeginInvoke(new Action<string>(Log), msg); return; }
            txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}");
            Logger.Info("Debug", msg);
        }
    }
}
