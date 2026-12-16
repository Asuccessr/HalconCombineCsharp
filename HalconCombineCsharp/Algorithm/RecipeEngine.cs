#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using HalconCombineCsharp.Core;
using HalconCombineCsharp.Infra;

namespace HalconCombineCsharp.Algorithm
{
    /// <summary>
    /// 链路执行引擎：按配方装配节点列表，按 Order 顺序执行，跳过未启用节点。
    /// 单节点异常 → 整帧 NG 并记录轨迹，不拖垮主循环。
    /// </summary>
    public class RecipeEngine
    {
        private readonly List<IAlgorithmStep> _chain = new List<IAlgorithmStep>();

        public IReadOnlyList<IAlgorithmStep> Chain => _chain;

        /// <summary>按配方重建链路：清旧链、建新节点、灌参数、排序。</summary>
        public void BuildChain(RecipeModel recipe)
        {
            ReleaseChain();                                  // 先释放旧链，防句柄泄漏
            if (recipe?.Steps == null) return;

            foreach (var cfg in recipe.Steps)
            {
                var step = StepRegistry.Create(cfg.NodeId);  // 工厂创建
                // param 可能是空对象，做空值兜底
                var json = cfg.Param.ValueKind == JsonValueKind.Undefined
                           ? "{}" : cfg.Param.GetRawText();
                step.LoadParam(json);                         // 灌 JSON 参数
                step.IsEnabled = cfg.Enabled;
                step.Order = cfg.Order;
                _chain.Add(step);
            }
            _chain.Sort((a, b) => a.Order.CompareTo(b.Order)); // 关键：按配方顺序
        }

        /// <summary>执行一整帧。返回聚合结果（含每步状态、耗时与错误）。</summary>
        public StepResult Run(VisionContext ctx)
        {
            var agg = new StepResult { NodeId = "(chain)" };
            for (int i = 0; i < _chain.Count; i++)
            {
                var step = _chain[i];
                var info = new StepRunInfo
                {
                    Order = step.Order, NodeId = step.NodeId,
                    DisplayName = step.DisplayName, Enabled = step.IsEnabled
                };

                if (!step.IsEnabled)                        // 未启用直接跳过
                {
                    info.Status = StepRunStatus.Skipped;
                    agg.Steps.Add(info);
                    ctx.Trace.Add($"- {step.DisplayName} 跳过");
                    continue;
                }

                var sw = Stopwatch.StartNew();
                try
                {
                    step.Execute(ctx);                      // 节点内部读写 ctx
                    sw.Stop();
                    info.Status = StepRunStatus.Ok;
                    info.CostMs = sw.ElapsedMilliseconds;
                    info.Summary = BuildSummary(step, ctx);

                    // 判据型 NG：本节点产出的测量项有超差 → 标 JudgeNg（不中断链路）
                    if (ctx.Results.TryGetValue(step.NodeId, out var rr) && rr.Measures.Count > 0)
                    {
                        var bad = rr.Measures.Where(m => !m.IsOk).ToList();
                        if (bad.Count > 0)
                        {
                            info.Status = StepRunStatus.JudgeNg;
                            info.Error = string.Join("; ", bad.Select(m =>
                                $"{m.Name}={m.Value:F3} ∉[{m.Lower:F3},{m.Upper:F3}]"));
                        }
                    }

                    agg.Steps.Add(info);
                    ctx.Trace.Add($"{step.Order}. {step.DisplayName} {info.Status} {info.CostMs}ms");
                }
                catch (Exception ex)
                {
                    sw.Stop();
                    info.Status = StepRunStatus.Fail;
                    info.CostMs = sw.ElapsedMilliseconds;
                    info.Error = ex.Message;
                    agg.Steps.Add(info);

                    agg.Success = false;
                    agg.ErrorMsg = $"[{step.DisplayName}] {ex.Message}";
                    ctx.Trace.Add($"{step.Order}. {step.DisplayName} FAIL {ex.Message}");
                    Logger.Error("Algorithm", agg.ErrorMsg, ex);

                    // 失败点之后的节点标为"未执行"，便于流程诊断
                    for (int j = i + 1; j < _chain.Count; j++)
                    {
                        var s2 = _chain[j];
                        agg.Steps.Add(new StepRunInfo
                        {
                            Order = s2.Order, NodeId = s2.NodeId, DisplayName = s2.DisplayName,
                            Enabled = s2.IsEnabled,
                            Status = s2.IsEnabled ? StepRunStatus.NotRun : StepRunStatus.Skipped
                        });
                    }
                    break;                                  // 单节点失败即停止，整帧判 NG
                }
            }
            agg.CostMs = ctx.Sw.ElapsedMilliseconds;
            return agg;
        }

        /// <summary>为成功节点生成一句摘要（数量/分数/测量值/机械坐标）。</summary>
        private static string BuildSummary(IAlgorithmStep step, VisionContext ctx)
        {
            switch (step.NodeId)
            {
                case "BlobAnalyze":
                    return ctx.Results.TryGetValue("BlobAnalyze", out var b) ? $"数量={b.Count}" : "";
                case "RegionCountJudge":
                    return ctx.Results.TryGetValue("RegionCountJudge", out var rj) ? $"数量={rj.Count}" : "";
                case "ShapeMatch":
                    return ctx.Results.TryGetValue("ShapeMatch", out var s) ? $"分数={s.MatchScore:F3} 数量={s.Count}" : "";
                case "Measure":
                    return ctx.Results.TryGetValue("Measure", out var m) && m.Measures.Count > 0
                        ? $"{m.Measures[0].Name}={m.Measures[0].Value:F3}" : "";
                case "CalibTransform":
                    return ctx.Results.TryGetValue("CalibTransform", out var c) && c.Targets.Count > 0
                        ? $"机械({c.Targets[0].MechX:F2},{c.Targets[0].MechY:F2})" : "";
                default:
                    return "";
            }
        }

        /// <summary>释放整条链持有的非托管资源（模型句柄、卡尺句柄…）。</summary>
        public void ReleaseChain()
        {
            foreach (var s in _chain) s.Release();
            _chain.Clear();
        }
    }
}
