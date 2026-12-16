#nullable disable
using System;
using System.Text.Json;
using HalconDotNet;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>卡尺测量参数。</summary>
    public class MeasureParam
    {
        public double Sigma { get; set; } = 1.0;         // 平滑
        public double EdgeThreshold { get; set; } = 20;  // 边缘阈值
        public string Transition { get; set; } = "all";  // 边缘极性
        public string Select { get; set; } = "first";    // 边缘选择
        public double Target { get; set; } = 0;          // 目标值（px）
        public double Tolerance { get; set; } = 0;       // 公差±（px，>0 才判定）
    }

    /// <summary>
    /// 卡尺测量节点：替代原 executMsm_Click（GenMeasureRectangle2 + MeasurePairs）。
    /// 位姿来自 ctx.Pose（由匹配/Blob 或手动绘制卡尺写入）；句柄在 Release() 中关闭。
    /// </summary>
    public sealed class StepMeasure : StepBase
    {
        public override string NodeId => "Measure";
        public override string DisplayName => "卡尺测量";
        public override string Category => "测量";

        public MeasureParam P { get; set; } = new MeasureParam();

        private HTuple _measureHandle = new HTuple();

        public override void Execute(VisionContext ctx)
        {
            var src = ctx.Get("gray") ?? ctx.Image
                ?? throw new InvalidOperationException("测量缺少输入图像");
            if (ctx.Pose == null || !ctx.Pose.Valid)
                throw new InvalidOperationException("测量缺少位姿：请先匹配/Blob 定位或手动绘制卡尺");

            double row = ctx.Pose.Row, col = ctx.Pose.Col, phi = ctx.Pose.Phi;
            double len1 = ctx.Pose.Len1, len2 = ctx.Pose.Len2;
            if (len1 <= 0 || len2 <= 0) { len1 = 20; len2 = 5; } // 位姿缺尺寸时兜底

            HOperatorSet.GetImageSize(src, out HTuple w, out HTuple h);

            // 旧句柄先关闭，防重复释放/句柄泄漏
            if (_measureHandle != null && _measureHandle.TupleLength() > 0)
                HOperatorSet.CloseMeasure(_measureHandle);
            _measureHandle = new HTuple();

            HOperatorSet.GenMeasureRectangle2(row, col, phi, len1, len2, w, h,
                                              "nearest_neighbor", out _measureHandle);

            HOperatorSet.MeasurePairs(src, _measureHandle, P.Sigma, P.EdgeThreshold,
                P.Transition, P.Select,
                out _, out _, out _, out _, out _, out _,
                out HTuple intraDist, out HTuple interDist);

            var res = new StepResult { NodeId = NodeId };
            if (intraDist.TupleLength() > 0)
            {
                // 公差>0 才做判据；否则保持"不判定"（0~1e9 恒通过）
                double lo = P.Tolerance > 0 ? P.Target - P.Tolerance : 0;
                double hi = P.Tolerance > 0 ? P.Target + P.Tolerance : 1e9;
                res.Measures.Add(new MeasureItem
                {
                    Name = "卡尺间距", Value = intraDist[0].D, Lower = lo, Upper = hi
                });
            }
            ctx.Results[NodeId] = res;

            // 生成卡尺轮廓，交给页面绘制（算法层不直接操作控件）
            HOperatorSet.GenRectangle2ContourXld(out HObject contour, row, col, phi, len1, len2);
            ctx.Set("caliperContour", contour);
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<MeasureParam>(json) ?? new MeasureParam();
        }
        public override void Reset() => P = new MeasureParam();

        public override void Release()
        {
            if (_measureHandle != null && _measureHandle.TupleLength() > 0)
            {
                HOperatorSet.CloseMeasure(_measureHandle);
                _measureHandle = new HTuple();
            }
        }
    }
}
