#nullable disable
using System;
using System.Text.Json;
using HalconDotNet;
using HalconCombineCsharp.attrs;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>二值化节点：替代原 btnThreshold_Click + ProG_SelectedGridItemChanged，复用 attrs.Threshold。</summary>
    public sealed class StepBinarize : StepBase
    {
        public override string NodeId => "Binarize";
        public override string DisplayName => "二值化";
        public override string Category => "预处理";

        /// <summary>参数对象，PropertyGrid 直接绑定它。</summary>
        public Threshold P { get; set; } = new Threshold { MinGray = 0, MaxGray = 128 };

        public override void Execute(VisionContext ctx)
        {
            var gray = ctx.Get("gray") ?? ctx.Image
                ?? throw new InvalidOperationException("二值化缺少灰度输入");

            // 与现有逻辑一致：灰度夹紧到 0~255，min 不大于 max
            double min = P.MinGray < 0 ? 0 : (P.MinGray > 255 ? 255 : P.MinGray);
            double max = P.MaxGray < 0 ? 0 : (P.MaxGray > 255 ? 255 : P.MaxGray);
            if (min > max) min = max;

            HOperatorSet.Threshold(gray, out HObject region, min, max);
            ctx.Set("thRegions", region);
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<Threshold>(json) ?? new Threshold();
        }
        public override void Reset() => P = new Threshold { MinGray = 0, MaxGray = 128 };
    }
}
