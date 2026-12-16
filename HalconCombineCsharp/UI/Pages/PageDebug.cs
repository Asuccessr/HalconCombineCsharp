#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Algorithm.Steps;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.Devices;
using HalconCombineCsharp.Infra;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI.Pages
{
    /// <summary>算法调试页（对齐图3）：左单步算子；右相机参数 + 节点参数（改动实时重跑）+ 状态 + 日志。</summary>
    public partial class PageDebug : UserControl
    {
        private VisionApp _app;
        private HWindowHost _source, _result;
        private VisionContext _ctx;
        private bool _wired;

        // 参数改动 → 防抖后重跑当前算子并刷新图像
        private System.Windows.Forms.Timer _debounce;
        private Action _currentRerun;
        private int _currentChainIndex = -1;

        private readonly StepGray _gray = new StepGray();
        private readonly StepBinarize _bin = new StepBinarize();
        private readonly StepConnection _conn = new StepConnection();
        private readonly StepSelectShape _sel = new StepSelectShape();
        private readonly StepMorph _morph = new StepMorph();
        private readonly StepAlign _align = new StepAlign();
        private readonly StepCrop _crop = new StepCrop();
        private readonly StepBlob _blob = new StepBlob();
        private readonly StepShapeMatch _match = new StepShapeMatch();
        private readonly StepMeasure _measure = new StepMeasure();

        public PageDebug() { InitializeComponent(); }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (AppServices.App == null) return;   // 设计器/未装配时直接退出
            if (_wired) return;
            _wired = true;

            _app = AppServices.App;
            _source = AppServices.Source;
            _result = AppServices.Result;

            Theme.Apply(this);

            // 参数防抖：连续拖动滑块只在停手后跑一次
            _debounce = new System.Windows.Forms.Timer { Interval = 150 };
            _debounce.Tick += (s, ev) =>
            {
                _debounce.Stop();
                try { _currentRerun?.Invoke(); }
                catch (Exception ex) { Log("参数刷新失败：" + ex.Message); }
            };

            btnGrab.Click += (s, ev) => LoadImage();
            btnGray.Click += (s, ev) => DoGray();
            btnBinarize.Click += (s, ev) => DoBinarize();
            btnConn.Click += (s, ev) => DoConnection();
            btnSelect.Click += (s, ev) => DoSelectShape();
            btnMorph.Click += (s, ev) => DoMorph();
            btnAlign.Click += (s, ev) => DoAlign();
            btnCrop.Click += (s, ev) => DoCrop();
            btnBlobParam.Click += (s, ev) => { ShowParam(_blob.P, RefreshBlob); Log("打开 Blob 参数"); };
            btnBlobRun.Click += (s, ev) => DoBlob();
            btnTrain.Click += (s, ev) => DoTrain();
            btnLoadModel.Click += (s, ev) => DoLoadModel();
            btnMatch.Click += (s, ev) => DoMatch();
            btnDrawCaliper.Click += (s, ev) => DoDrawCaliper();
            btnMeasure.Click += (s, ev) => DoMeasure();
            btnClear.Click += (s, ev) => DoClear();
            btnWriteRecipe.Click += (s, ev) => WriteBackToRecipe();

            cboTrigger.Items.AddRange(new object[] { "硬触发", "软触发" });
            cboTrigger.SelectedIndex = 0;
            cboTrigger.SelectedIndexChanged += (s, ev) =>
                _app.Camera.SetTriggerMode(cboTrigger.SelectedIndex == 0 ? TriggerMode.Hard : TriggerMode.Soft);
            trkExposure.ValueChanged += (s, ev) => { lblExposureVal.Text = trkExposure.Value.ToString(); _app.Camera.SetExposure(trkExposure.Value); };
            trkGain.ValueChanged += (s, ev) => { lblGainVal.Text = trkGain.Value.ToString(); _app.Camera.SetGain(trkGain.Value); };

            ConfigureCameraForDevice();
            _app.RecipeChanged += UpdateModelStatus;
            _app.RecipeChanged += PopulateChain;
            lstChain.SelectedIndexChanged += (s, ev) => SelectChainNode(lstChain.SelectedIndex);
            btnDebugRun.Click += (s, ev) => DebugRunTo(_currentChainIndex);
            UpdateModelStatus();
            PopulateChain();
            ShowParam(_bin.P, RefreshBinarize);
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

        /// <summary>显示当前配方里模板匹配节点的模型路径与是否存在（调试/在线共用同一配方）。</summary>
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

        /// <summary>把调试页调好的各节点参数整组写回当前配方并应用。</summary>
        private void WriteBackToRecipe()
        {
            var dict = new Dictionary<string, string>
            {
                ["Gray"] = _gray.SaveParam(),
                ["Binarize"] = _bin.SaveParam(),
                ["Connection"] = _conn.SaveParam(),
                ["SelectShape"] = _sel.SaveParam(),
                ["Morph"] = _morph.SaveParam(),
                ["Align"] = _align.SaveParam(),
                ["Crop"] = _crop.SaveParam(),
                ["BlobAnalyze"] = _blob.SaveParam(),
                ["ShapeMatch"] = _match.SaveParam(),
                ["Measure"] = _measure.SaveParam(),
            };
            if (_app.WriteRecipeParams(dict, out int n, out string msg))
                Log($"✔ {msg}");
            else
                Log("写入配方失败：" + msg);
            UpdateModelStatus();
        }

        /// <summary>把训练/加载得到的模板路径写回当前配方并应用（调试→在线同步）。</summary>
        private void SyncModelToRecipe(string path)
        {
            string store = path ?? "";
            var bd = AppContext.BaseDirectory;
            if (!string.IsNullOrEmpty(bd) && store.StartsWith(bd, StringComparison.OrdinalIgnoreCase))
                store = store.Substring(bd.Length).Replace('\\', '/'); // 存相对路径，便于迁移

            if (_app.SetShapeModelPath(store, out var msg)) Log($"✔ {msg}（模板={store}）");
            else Log("模板同步到配方失败：" + msg);
            UpdateModelStatus();
        }

        /// <summary>离线图片相机时曝光/增益无效，明确提示并置灰，避免"滑动无反应"的误解。</summary>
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

        /// <summary>切换右侧参数编辑器到指定节点，并登记"改动后重跑哪个算子"。</summary>
        private void ShowParam(object p, Action rerun)
        {
            _currentRerun = rerun;
            paramHost.Controls.Clear();
            var editor = ParamEditor.Build(p, () => { _debounce?.Stop(); _debounce?.Start(); });
            editor.Dock = DockStyle.Fill;
            paramHost.Controls.Add(editor);
        }

        private bool EnsureCtx()
        {
            if (_ctx == null || _ctx.Image == null) { MessageBox.Show("请先采集图像"); return false; }
            return true;
        }

        private HObject BaseGray() => _ctx.Get("gray") ?? _ctx.Image;
        private bool HasCtx => _ctx != null && _ctx.Image != null;

        // ---------------- 各算子"重跑并刷新"（供点击与防抖共用） ----------------
        private void RefreshBinarize()
        {
            if (!HasCtx) return;
            _bin.Execute(_ctx);
            _result.ShowWithOverlay(BaseGray(), _ctx.Get("thRegions"), "red");
        }
        private void RefreshSelectShape()
        {
            if (!HasCtx) return;
            _sel.Execute(_ctx);
            _result.ShowWithOverlay(BaseGray(), _ctx.Get("selectedRegions"), "green");
        }
        private void RefreshMorph()
        {
            if (!HasCtx) return;
            _morph.Execute(_ctx);
            _result.ShowWithOverlay(BaseGray(), _ctx.Get("regionOpening"), "green");
        }
        private void RefreshBlob()
        {
            if (!HasCtx) return;
            _blob.Execute(_ctx);
            _result.ShowWithOverlay(BaseGray(), _ctx.Get("blobOkRegion"), "green");
            if (_ctx.Pose.Valid) _result.DrawCross(_ctx.Pose.Row, _ctx.Pose.Col, true, 15);
        }
        private void RefreshMatch()
        {
            if (!HasCtx) return;
            _match.Execute(_ctx);
            var src = BaseGray();
            if (_ctx.Pose.Valid && _match.P.TplLen1 > 0)
            {
                HOperatorSet.GenRectangle2ContourXld(out HObject box, _ctx.Pose.Row, _ctx.Pose.Col,
                    _ctx.Pose.Phi, _match.P.TplLen1, _match.P.TplLen2);
                _result.ShowWithOverlay(src, box, "yellow");
                box.Dispose();
            }
            else
            {
                _result.ShowImage(src);
                if (_ctx.Pose.Valid) _result.DrawCross(_ctx.Pose.Row, _ctx.Pose.Col, true);
            }
        }
        private void RefreshMeasure()
        {
            if (!HasCtx) return;
            _measure.Execute(_ctx);
            _result.ShowWithOverlay(BaseGray(), _ctx.Get("caliperContour"), "blue");
        }

        // ---------------- 点击算子：切换参数 + 执行 ----------------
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

        private void DoGray()
        {
            if (!EnsureCtx()) return;
            Run(() => { _gray.Execute(_ctx); _result.ShowImage(_ctx.Get("gray")); }, "灰度化完成");
        }

        private void DoBinarize()
        {
            if (!EnsureCtx()) return;
            ShowParam(_bin.P, RefreshBinarize);
            Run(RefreshBinarize, "二值化完成");
        }

        private void DoConnection()
        {
            if (!EnsureCtx()) return;
            Run(() => { _conn.Execute(_ctx); _result.ShowWithOverlay(BaseGray(), _ctx.Get("connections"), "red"); }, "区域分割完成");
        }

        private void DoSelectShape()
        {
            if (!EnsureCtx()) return;
            ShowParam(_sel.P, RefreshSelectShape);
            Run(RefreshSelectShape, "特征筛选完成");
        }

        private void DoMorph()
        {
            if (!EnsureCtx()) return;
            ShowParam(_morph.P, RefreshMorph);
            Run(RefreshMorph, "形态学完成");
        }

        private void DoAlign()
        {
            if (!EnsureCtx()) return;
            Run(() => { _align.Execute(_ctx); _result.ShowWithOverlay(_ctx.Get("affineImage"), _ctx.Get("affineRegion"), "red"); }, "仿射变换完成");
        }

        private void DoCrop()
        {
            if (!EnsureCtx()) return;
            Run(() => { _crop.Execute(_ctx); _result.ShowImage(_ctx.Get("cropImage")); }, "抠图完成");
        }

        private void DoBlob()
        {
            if (!EnsureCtx()) return;
            ShowParam(_blob.P, RefreshBlob);
            Run(() =>
            {
                RefreshBlob();
                int count = _ctx.Results.TryGetValue("BlobAnalyze", out var r) ? r.Count : 0;
                Log($"Blob 完成：总数={count}");
            }, "Blob 检测完成");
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
                    ShowParam(_match.P, RefreshMatch);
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
                try { _match.LoadModel(dlg.FileName); ShowParam(_match.P, RefreshMatch); SyncModelToRecipe(dlg.FileName); Log("模板已加载：" + Path.GetFileName(dlg.FileName)); }
                catch (Exception ex) { Log("加载模板失败：" + ex.Message); }
            }
        }

        private void DoMatch()
        {
            if (!EnsureCtx()) return;
            ShowParam(_match.P, RefreshMatch);
            Run(() =>
            {
                RefreshMatch();
                double score = _ctx.Results.TryGetValue("ShapeMatch", out var r) ? r.MatchScore : 0;
                Log($"匹配完成，分数：{score:F3}");
            }, "模板匹配完成");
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
                UpdateCoord();
                Log($"卡尺就绪：中心=({row[0].D:F1},{col[0].D:F1})，Len1={l1[0].D:F1}，Len2={l2[0].D:F1}");
            });
        }

        private void DoMeasure()
        {
            if (!EnsureCtx()) return;
            ShowParam(_measure.P, RefreshMeasure);
            Run(() =>
            {
                RefreshMeasure();
                bool has = _ctx.Results.TryGetValue("Measure", out var r) && r.Measures.Count > 0;
                Log(has ? $"测量完成：{_ctx.Results["Measure"].Measures[0].Value:F3} px" : "测量完成：未找到成对边缘");
            }, "执行测量完成");
        }

        private void DoClear()
        {
            if (_ctx == null) { _result.Clear(); return; }
            _result.ShowImage(BaseGray());
            Log("已清空绘制");
        }

        private void Run(Action action, string okMsg)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                action();
                sw.Stop();
                lblCost.Text = $"耗时 {sw.ElapsedMilliseconds} ms";
                UpdateCoord();
                Log(okMsg);
            }
            catch (Exception ex)
            {
                sw.Stop();
                Log("异常：" + ex.Message);
                Logger.Error("Debug", ex.Message, ex);
            }
        }

        private void UpdateCoord()
        {
            lblCoord.Text = (_ctx != null && _ctx.Pose != null && _ctx.Pose.Valid)
                ? $"坐标 ({_ctx.Pose.Col:F0}, {_ctx.Pose.Row:F0})" : "坐标 -";
        }

        // ---------------- 当前配方链路调试 ----------------

        /// <summary>把当前配方的链路填进中间列表（随配方切换刷新）。</summary>
        private void PopulateChain()
        {
            if (IsDisposed || lstChain == null) return;
            if (InvokeRequired) { BeginInvoke(new Action(PopulateChain)); return; }
            if (_app == null) return;

            int sel = lstChain.SelectedIndex;
            lstChain.BeginUpdate();
            lstChain.Items.Clear();
            var chain = _app.Engine.Chain;
            for (int i = 0; i < chain.Count; i++)
            {
                var st = chain[i];
                lstChain.Items.Add($"{i + 1}. {st.DisplayName}   {(st.IsEnabled ? "启用" : "禁用")}");
            }
            lstChain.EndUpdate();
            if (sel >= 0 && sel < lstChain.Items.Count) lstChain.SelectedIndex = sel;
        }

        /// <summary>选中链路节点：右侧显示该节点参数，并把"重跑"绑定为运行到该步。</summary>
        private void SelectChainNode(int index)
        {
            if (_app == null) return;
            var chain = _app.Engine.Chain;
            if (index < 0 || index >= chain.Count) return;
            _currentChainIndex = index;
            var st = chain[index];
            object p = st.GetType().GetProperty("P")?.GetValue(st);
            lblParamHeader.Text = $"节点参数：{st.DisplayName}（第 {index + 1} 步）";
            ShowParam(p, () => DebugRunTo(index));
        }

        /// <summary>以已采集图像复制一份上下文，按配方顺序执行到第 index 步并显示该步输出。</summary>
        private void DebugRunTo(int index)
        {
            if (!EnsureCtx() || _app == null) return;
            var chain = _app.Engine.Chain;
            if (index < 0 || index >= chain.Count) { Log("请先在中间链路列表选择节点"); return; }
            if (_app.Inspection.IsRunning) _app.Inspection.Stop();

            var runCtx = new VisionContext { Image = _ctx.Image.CopyObj(1, -1), Recipe = _app.Current, Calib = _app.Calib };
            var swAll = Stopwatch.StartNew();
            string fail = null; int ran = 0;
            try
            {
                for (int i = 0; i <= index && i < chain.Count; i++)
                {
                    var st = chain[i];
                    if (!st.IsEnabled) continue;
                    try { st.Execute(runCtx); ran++; }
                    catch (Exception ex) { fail = $"第 {i + 1} 步 [{st.DisplayName}] 失败：{ex.Message}"; break; }
                }
                swAll.Stop();
                var target = chain[index];
                if (fail != null) Log(fail);
                else if (!target.IsEnabled) Log($"节点 [{target.DisplayName}] 未启用");
                ShowNodeOutput(target, runCtx);
                lblCost.Text = $"耗时 {swAll.ElapsedMilliseconds} ms";
                lblCoord.Text = runCtx.Pose.Valid ? $"坐标 ({runCtx.Pose.Col:F0}, {runCtx.Pose.Row:F0})" : "坐标 -";
                Log($"调试运行到第 {index + 1} 步 [{target.DisplayName}]（执行 {ran} 步）");
            }
            catch (Exception ex) { Log("调试运行异常：" + ex.Message); Logger.Error("Debug", ex.Message, ex); }
            finally { runCtx.Dispose(); }
        }

        /// <summary>按 NodeId 显示该节点的输出叠加（也覆盖 Acquire/CalibTransform/Output 这些没有按钮的节点）。</summary>
        private void ShowNodeOutput(IAlgorithmStep step, VisionContext ctx)
        {
            var baseImg = ctx.Get("gray") ?? ctx.Image;
            switch (step.NodeId)
            {
                case "Gray": _result.ShowImage(ctx.Get("gray") ?? ctx.Image); break;
                case "Binarize": _result.ShowWithOverlay(baseImg, ctx.Get("thRegions"), "red"); break;
                case "Connection": _result.ShowWithOverlay(baseImg, ctx.Get("connections"), "red"); break;
                case "SelectShape": _result.ShowWithOverlay(baseImg, ctx.Get("selectedRegions"), "green"); break;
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
