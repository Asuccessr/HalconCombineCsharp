#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HalconDotNet;
using HalconCombineCsharp.Core;

namespace HalconCombineCsharp.Algorithm
{
    /// <summary>
    /// 一帧检测的上下文：替代现有窗体里散落的全局 HObject（GrayImage/thRegions/...）。
    /// 所有中间图像、区域、结果都挂在 ctx 上，帧结束统一 Dispose，从根上治理内存泄漏。
    /// </summary>
    public sealed class VisionContext : IDisposable
    {
        /// <summary>当前流转主图（节点默认读它）。</summary>
        public HObject Image;

        /// <summary>主图在 Images 里的键，如 "gray"。</summary>
        public string ImageKey = "gray";

        /// <summary>中间图像/区域容器：key 复用原有变量名，降低迁移成本。</summary>
        public Dictionary<string, HObject> Images = new Dictionary<string, HObject>();

        /// <summary>各节点输出结果，key = NodeId。</summary>
        public Dictionary<string, StepResult> Results = new Dictionary<string, StepResult>();

        public RecipeModel Recipe;           // 当前配方（只读）
        public CalibInfo Calib;              // 标定信息（像素→机械坐标）
        public PoseResult Pose = new PoseResult(); // 当前目标位姿（替代原 _poseRow/_poseCol）
        public int Index;                    // 工件序号
        public Stopwatch Sw = Stopwatch.StartNew(); // 节拍计时
        public List<string> Trace = new List<string>(); // 本帧执行轨迹（排障用）

        /// <summary>安全写图像槽：写入前释放同 key 的旧对象，避免多次 Execute 造成句柄堆积。</summary>
        public void Set(string key, HObject obj)
        {
            if (Images.TryGetValue(key, out var old) && !ReferenceEquals(old, obj))
                old?.Dispose();
            Images[key] = obj;
        }

        /// <summary>取图像槽，未命中返回 null（由节点自行判空并抛业务异常）。</summary>
        public HObject Get(string key) =>
            Images.TryGetValue(key, out var v) ? v : null;

        /// <summary>帧结束释放所有非托管对象，禁止把 ctx 内对象带到下一帧。</summary>
        public void Dispose()
        {
            foreach (var o in Images.Values)
                o?.Dispose();
            // 主图若不在容器里（典型：采集结果直接挂 Image），也要释放，避免泄漏
            if (Image != null && !Images.Values.Any(v => ReferenceEquals(v, Image)))
                Image.Dispose();
            Images.Clear();
            Image = null;
        }
    }

    /// <summary>单个节点的执行结果。聚合后用于判定与追溯。</summary>
    public class StepResult
    {
        public string NodeId;
        public bool Success = true;
        public double MatchScore;                  // 匹配分数（匹配节点用）
        public int Count;                          // 目标数量
        public List<TargetInfo> Targets = new List<TargetInfo>();   // 每个目标（位姿 + 机械坐标）
        public List<MeasureItem> Measures = new List<MeasureItem>();// 测量项
        public long CostMs;                        // 该节点耗时
        public string ErrorMsg;
        public List<StepRunInfo> Steps = new List<StepRunInfo>(); // 链路逐步执行记录
    }

    /// <summary>单个节点在某帧中的执行状态。</summary>
    public enum StepRunStatus { Skipped, Ok, Fail, JudgeNg, NotRun }

    /// <summary>链路逐步执行信息（用于诊断"哪一步出的问题"）。</summary>
    public class StepRunInfo
    {
        public int Order;
        public string NodeId;
        public string DisplayName;
        public bool Enabled;
        public StepRunStatus Status = StepRunStatus.NotRun;
        public long CostMs;
        public string Error;
        public string Summary;
    }

    /// <summary>目标位姿：像素坐标 + 机械坐标。</summary>
    public class TargetInfo
    {
        public double Row, Col, Phi, Score;        // 像素位姿
        public double MechX, MechY, MechA;         // 机械坐标（标定后填充）
    }

    /// <summary>测量项（含公差判定）。</summary>
    public class MeasureItem
    {
        public string Name;                        // 如 "孔距"
        public double Value;                        // 实测值
        public double Lower, Upper;                 // 公差上下限
        public bool IsOk => Value >= Lower && Value <= Upper;
    }

    /// <summary>位姿结果，替代原 _poseRow/_poseCol/_posePhi + PoseSource。</summary>
    public class PoseResult
    {
        public PoseSource Source = PoseSource.None; // 复用现有枚举语义
        public double Row, Col, Phi, Len1, Len2;
        public bool Valid;
    }

    /// <summary>位姿来源（沿用现有定义）。</summary>
    public enum PoseSource { None, FromBlob, FromShapeMatch, FromManualCaliper }
}
