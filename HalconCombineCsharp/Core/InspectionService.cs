#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalconDotNet;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Devices;
using HalconCombineCsharp.Infra;

namespace HalconCombineCsharp.Core
{
    /// <summary>一帧检测结果。Display 为交给 UI 显示的图像副本，订阅方负责释放。</summary>
    public class InspectionFrame
    {
        public bool Ok;
        public HObject Display;              // UI 负责 Dispose
        public HObject Overlay;              // 可选叠加区域（如缺陷区域），UI 负责 Dispose
        public long CostMs;
        public int Count;                    // 目标数量
        public double? MeasureValue;         // 首个测量值（若有）
        public string Error;
        public DateTime Time = DateTime.Now;
        public bool PoseValid;               // 位姿是否有效
        public double Row, Col, Phi;         // 当前位置（像素）
        public List<string> Trace = new List<string>();
        public List<StepRunInfo> Steps = new List<StepRunInfo>(); // 每步执行状态
    }

    /// <summary>追溯记录（仅元数据，不含图像，可安全被多页读取）。</summary>
    public class FrameRecord
    {
        public DateTime Time = DateTime.Now;
        public int Index;
        public bool Ok;
        public long CostMs;
        public int Count;
        public double? MeasureValue;
        public string Error;
        public List<StepRunInfo> Steps = new List<StepRunInfo>(); // 每步执行状态（供追溯/诊断）
    }

    /// <summary>
    /// 检测调度：把"采集 → 执行链路 → 判定统计 → 推 UI"串起来。
    /// 连续检测跑在独立工作线程，UI 只通过事件刷新，绝不在 UI 线程跑算法。
    /// </summary>
    public class InspectionService
    {
        private readonly ICamera _camera;
        private readonly RecipeEngine _engine;
        private RecipeModel _recipe;
        private CalibInfo _calib;
        private readonly StatsService _stats;

        private CancellationTokenSource _cts;
        private readonly ConcurrentQueue<FrameRecord> _history = new ConcurrentQueue<FrameRecord>();

        public bool IsRunning { get; private set; }
        public StatsService Stats => _stats;

        /// <summary>单帧完成事件（后台线程触发）。**仅由显示页订阅**，由其负责释放 frame.Display。</summary>
        public event Action<InspectionFrame> FrameReady;

        public InspectionService(ICamera camera, RecipeEngine engine, StatsService stats)
        {
            _camera = camera;
            _engine = engine;
            _stats = stats;
        }

        /// <summary>装载/热切换配方（调用前应先停止连续检测）。</summary>
        public void UseRecipe(RecipeModel recipe, CalibInfo calib)
        {
            _recipe = recipe;
            _calib = calib;
            _engine.BuildChain(recipe);
            Logger.Info("Recipe", $"已装载配方：{recipe?.RecipeName}");
        }

        /// <summary>执行单帧检测（同步，供单张采集调用）。调用方负责释放返回的 Display。</summary>
        public InspectionFrame StepOnce()
        {
            HObject img = null;
            VisionContext ctx = null;
            try
            {
                img = _camera.GrabImage(3000);
                if (img == null)
                {
                    var f0 = new InspectionFrame { Ok = false, Error = "未采集到图像" };
                    Record(new FrameRecord { Ok = false, Error = f0.Error });
                    return f0;
                }

                ctx = new VisionContext
                {
                    Image = img,
                    Recipe = _recipe,
                    Calib = _calib,
                    Index = _stats.Total + 1
                };

                var agg = _engine.Run(ctx);

                // 判定：链路失败 或 任一测量项超差 → NG
                bool ok = agg.Success &&
                          !ctx.Results.Values.Any(r => r.Measures.Any(m => !m.IsOk));

                double? value = ctx.Results.Values
                    .SelectMany(r => r.Measures).Select(m => (double?)m.Value).FirstOrDefault();
                int count = ctx.Results.Values.Sum(r => r.Count);

                // 克隆一份给 UI 显示（本帧 ctx 随后会释放）
                HObject display = ctx.Image.CopyObj(1, -1);
                HObject overlay = null;
                try { var dr = ctx.Get("defectRegions"); if (dr != null) overlay = dr.CopyObj(1, -1); } catch { }

                _stats.Add(ok);
                bool poseValid = ctx.Pose != null && ctx.Pose.Valid;
                var frame = new InspectionFrame
                {
                    Ok = ok, Display = display, Overlay = overlay, CostMs = agg.CostMs,
                    Count = count, MeasureValue = value,
                    Error = agg.ErrorMsg, Trace = ctx.Trace,
                    PoseValid = poseValid,
                    Row = poseValid ? ctx.Pose.Row : 0,
                    Col = poseValid ? ctx.Pose.Col : 0,
                    Phi = poseValid ? ctx.Pose.Phi : 0,
                    Steps = agg.Steps
                };
                Record(new FrameRecord
                {
                    Ok = ok, CostMs = agg.CostMs, Count = count,
                    MeasureValue = value, Error = agg.ErrorMsg, Steps = agg.Steps
                });
                return frame;
            }
            catch (Exception ex)
            {
                _stats.Add(false);
                Logger.Error("Inspection", "单帧检测异常", ex);
                Record(new FrameRecord { Ok = false, Error = ex.Message });
                return new InspectionFrame { Ok = false, Error = ex.Message };
            }
            finally
            {
                // 释放本帧所有对象（img 若已挂到 ctx，由 ctx.Dispose 统一释放）
                if (ctx != null) ctx.Dispose();
                else img?.Dispose();
            }
        }

        private void Record(FrameRecord r)
        {
            r.Index = _stats.Total;
            _history.Enqueue(r);
            while (_history.Count > 5000) _history.TryDequeue(out _); // 上限保护
        }

        public List<FrameRecord> GetHistory() => _history.ToList();

        public void ClearHistory()
        {
            while (_history.TryDequeue(out _)) { }
        }

        /// <summary>启动连续检测（后台线程循环）。</summary>
        public void StartContinuous(int intervalMs = 200)
        {
            if (IsRunning) return;
            IsRunning = true;
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            Logger.Info("Inspection", "开始连续检测");

            Task.Factory.StartNew(() =>
            {
                while (!token.IsCancellationRequested)
                {
                    var frame = StepOnce();
                    var handler = FrameReady;
                    if (handler != null) handler(frame);
                    else { frame.Display?.Dispose(); frame.Overlay?.Dispose(); }   // 无订阅者时自行释放，防泄漏

                    try { Task.Delay(intervalMs, token).Wait(token); }
                    catch { break; }
                }
                IsRunning = false;
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        public void Stop()
        {
            try { _cts?.Cancel(); _cts?.Dispose(); } catch { }
            _cts = null;
            IsRunning = false;
            Logger.Info("Inspection", "停止连续检测");
        }
    }
}
