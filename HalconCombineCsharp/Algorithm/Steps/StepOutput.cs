#nullable disable
using System;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>坐标转换节点：像素坐标 → 机械坐标（调用 ctx.Calib 统一入口）。</summary>
    public sealed class StepCalibTransform : StepBase
    {
        public override string NodeId => "CalibTransform";
        public override string DisplayName => "坐标转换";
        public override string Category => "输出";

        public override void Execute(VisionContext ctx)
        {
            if (ctx.Pose == null || !ctx.Pose.Valid)
                return; // 无位姿则跳过（不视为错误）
            if (ctx.Calib == null || !ctx.Calib.IsValid)
                throw new InvalidOperationException("缺少有效标定文件，无法坐标转换");

            // Halcon 约定：列=图像 x，行=图像 y；机械坐标系由标定矩阵决定
            ctx.Calib.PixelToMechanical(ctx.Pose.Col, ctx.Pose.Row,
                out double mx, out double my);

            var res = new StepResult { NodeId = NodeId };
            res.Targets.Add(new TargetInfo
            {
                Row = ctx.Pose.Row, Col = ctx.Pose.Col, Phi = ctx.Pose.Phi,
                MechX = mx, MechY = my, MechA = ctx.Pose.Phi
            });
            ctx.Results[NodeId] = res;
            ctx.Trace.Add($"坐标转换：像素({ctx.Pose.Col:F1},{ctx.Pose.Row:F1}) → 机械({mx:F3},{my:F3})");
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }

    /// <summary>结果输出节点：占位。真实通讯由独立 CommService 状态机（M6）负责，算法层不感知通讯。</summary>
    public sealed class StepOutput : StepBase
    {
        public override string NodeId => "Output";
        public override string DisplayName => "结果输出";
        public override string Category => "输出";

        public override void Execute(VisionContext ctx)
        {
            ctx.Trace.Add("结果输出（通讯由 CommService 负责）");
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }
}
