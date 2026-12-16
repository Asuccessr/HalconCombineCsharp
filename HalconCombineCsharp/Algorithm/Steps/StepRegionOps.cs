#nullable disable
using System;
using System.Text.Json;
using HalconDotNet;

namespace HalconCombineCsharp.Algorithm.Steps
{
    // ============ ReduceDomain（只减域，不裁剪） ============
    public class ReduceDomainParam
    {
        public string InputImage { get; set; } = "gray";
        public string InputRegion { get; set; } = "selectedRegions";
        public string OutputImage { get; set; } = "reducedImage";
    }
    public sealed class StepReduceDomain : StepBase
    {
        public override string NodeId => "ReduceDomain";
        public override string DisplayName => "减域(ReduceDomain)";
        public override string Category => "预处理";
        public ReduceDomainParam P { get; set; } = new ReduceDomainParam();

        public override void Execute(VisionContext ctx)
        {
            var img = ctx.Get(P.InputImage) ?? ctx.Image
                ?? throw new InvalidOperationException("ReduceDomain 缺少输入图像：" + P.InputImage);
            var reg = ctx.Get(P.InputRegion)
                ?? throw new InvalidOperationException("ReduceDomain 缺少输入区域：" + P.InputRegion);
            HOperatorSet.ReduceDomain(img, reg, out HObject reduced);
            ctx.Set(P.OutputImage, reduced);
        }
        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        { if (!string.IsNullOrWhiteSpace(json)) P = JsonSerializer.Deserialize<ReduceDomainParam>(json) ?? new ReduceDomainParam(); }
        public override void Reset() => P = new ReduceDomainParam();
    }

    // ============ DerivateGauss（高斯导数） ============
    public class DerivateGaussParam
    {
        public string InputImage { get; set; } = "reducedImage";
        public string OutputImage { get; set; } = "derivGauss";
        public double Sigma { get; set; } = 1;
        public string Component { get; set; } = "gradient";
    }
    public sealed class StepDerivateGauss : StepBase
    {
        public override string NodeId => "DerivateGauss";
        public override string DisplayName => "高斯导数(DerivateGauss)";
        public override string Category => "预处理";
        public DerivateGaussParam P { get; set; } = new DerivateGaussParam();

        public override void Execute(VisionContext ctx)
        {
            var img = ctx.Get(P.InputImage) ?? ctx.Image
                ?? throw new InvalidOperationException("DerivateGauss 缺少输入图像：" + P.InputImage);
            HOperatorSet.DerivateGauss(img, out HObject deriv, P.Sigma, P.Component);
            ctx.Set(P.OutputImage, deriv);
        }
        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        { if (!string.IsNullOrWhiteSpace(json)) P = JsonSerializer.Deserialize<DerivateGaussParam>(json) ?? new DerivateGaussParam(); }
        public override void Reset() => P = new DerivateGaussParam();
    }

    // ============ FillUp（填充区域） ============
    public class FillUpParam
    {
        public string InputRegion { get; set; } = "selectedRegions";
        public string OutputRegion { get; set; } = "regionFillUp";
    }
    public sealed class StepFillUp : StepBase
    {
        public override string NodeId => "FillUp";
        public override string DisplayName => "填充(FillUp)";
        public override string Category => "预处理";
        public FillUpParam P { get; set; } = new FillUpParam();

        public override void Execute(VisionContext ctx)
        {
            var reg = ctx.Get(P.InputRegion)
                ?? throw new InvalidOperationException("FillUp 缺少输入区域：" + P.InputRegion);
            HOperatorSet.FillUp(reg, out HObject fill);
            ctx.Set(P.OutputRegion, fill);
        }
        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        { if (!string.IsNullOrWhiteSpace(json)) P = JsonSerializer.Deserialize<FillUpParam>(json) ?? new FillUpParam(); }
        public override void Reset() => P = new FillUpParam();
    }

    // ============ Difference（区域差集） ============
    public class DifferenceParam
    {
        public string InputRegion1 { get; set; } = "regionFillUp";
        public string InputRegion2 { get; set; } = "selectedRegions";
        public string OutputRegion { get; set; } = "regionDiff";
    }
    public sealed class StepDifference : StepBase
    {
        public override string NodeId => "Difference";
        public override string DisplayName => "差集(Difference)";
        public override string Category => "预处理";
        public DifferenceParam P { get; set; } = new DifferenceParam();

        public override void Execute(VisionContext ctx)
        {
            var r1 = ctx.Get(P.InputRegion1)
                ?? throw new InvalidOperationException("Difference 缺少输入区域1：" + P.InputRegion1);
            var r2 = ctx.Get(P.InputRegion2)
                ?? throw new InvalidOperationException("Difference 缺少输入区域2：" + P.InputRegion2);
            HOperatorSet.Difference(r1, r2, out HObject diff);
            ctx.Set(P.OutputRegion, diff);
        }
        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        { if (!string.IsNullOrWhiteSpace(json)) P = JsonSerializer.Deserialize<DifferenceParam>(json) ?? new DifferenceParam(); }
        public override void Reset() => P = new DifferenceParam();
    }

    // ============ RegionCountJudge（区域数量判定） ============
    public class RegionCountJudgeParam
    {
        public string InputRegion { get; set; } = "defectRegions";
        public string Name { get; set; } = "缺陷数";
        public double Lower { get; set; } = 0;
        public double Upper { get; set; } = 0;
    }
    public sealed class StepRegionCountJudge : StepBase
    {
        public override string NodeId => "RegionCountJudge";
        public override string DisplayName => "数量判定";
        public override string Category => "输出";
        public RegionCountJudgeParam P { get; set; } = new RegionCountJudgeParam();

        public override void Execute(VisionContext ctx)
        {
            var reg = ctx.Get(P.InputRegion)
                ?? throw new InvalidOperationException("RegionCountJudge 缺少输入区域：" + P.InputRegion);
            HOperatorSet.CountObj(reg, out HTuple cnt);
            int c = cnt.I;

            var res = new StepResult { NodeId = NodeId, Count = c };
            if (c > 0)
            {
                HOperatorSet.AreaCenter(reg, out HTuple area, out HTuple row, out HTuple col);
                for (int i = 0; i < c; i++)
                    res.Targets.Add(new TargetInfo { Row = row[i].D, Col = col[i].D });
            }
            res.Measures.Add(new MeasureItem { Name = P.Name, Value = c, Lower = P.Lower, Upper = P.Upper });
            ctx.Results[NodeId] = res;
        }
        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        { if (!string.IsNullOrWhiteSpace(json)) P = JsonSerializer.Deserialize<RegionCountJudgeParam>(json) ?? new RegionCountJudgeParam(); }
        public override void Reset() => P = new RegionCountJudgeParam();
    }
}
