#nullable disable
using System;
using System.Text.Json;
using HalconDotNet;
using HalconCombineCsharp.attrs;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>采集节点：实际采集由相机/InspectionService 完成，这里仅做透传，保持链路口径统一。</summary>
    public sealed class StepAcquire : StepBase
    {
        public override string NodeId => "Acquire";
        public override string DisplayName => "图像采集";
        public override string Category => "预处理";

        public override void Execute(VisionContext ctx)
        {
            if (ctx.Image == null)
                throw new InvalidOperationException("采集节点缺少输入图像（应由采集服务提供）");
            // 透传：图像已由 InspectionService/相机放入 ctx.Image
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }

    /// <summary>灰度化节点：替代原 btnGrayImage_Click（Rgb1ToGray）。</summary>
    public sealed class StepGray : StepBase
    {
        public override string NodeId => "Gray";
        public override string DisplayName => "灰度化";
        public override string Category => "预处理";

        public override void Execute(VisionContext ctx)
        {
            var src = ctx.Image ?? throw new InvalidOperationException("灰度化缺少输入图像");
            HObject gray = ToGray(src);      // 返回新对象，交给 ctx 管理生命周期
            ctx.Set("gray", gray);
            ctx.ImageKey = "gray";
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }

    /// <summary>连通域分割参数（可配置输入/输出 key）。</summary>
    public class ConnectionParam
    {
        public string InputRegion { get; set; } = "thRegions";
        public string OutputRegion { get; set; } = "connections";
    }

    /// <summary>连通域分割节点：替代原 BtnConnection_Click（Connection）。</summary>
    public sealed class StepConnection : StepBase
    {
        public override string NodeId => "Connection";
        public override string DisplayName => "区域分割";
        public override string Category => "预处理";

        public ConnectionParam P { get; set; } = new ConnectionParam();

        public override void Execute(VisionContext ctx)
        {
            var inKey = string.IsNullOrEmpty(P.InputRegion) ? "thRegions" : P.InputRegion;
            var region = ctx.Get(inKey)
                ?? throw new InvalidOperationException("区域分割缺少输入区域：" + inKey);
            HOperatorSet.Connection(region, out HObject conn);
            var outKey = string.IsNullOrEmpty(P.OutputRegion) ? "connections" : P.OutputRegion;
            ctx.Set(outKey, conn);
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<ConnectionParam>(json) ?? new ConnectionParam();
        }
        public override void Reset() => P = new ConnectionParam();
    }

    /// <summary>特征筛选节点：替代原 BtnSelect_Click（SelectShape），复用 attrs.Feature 参数类。</summary>
    public sealed class StepSelectShape : StepBase
    {
        public override string NodeId => "SelectShape";
        public override string DisplayName => "特征筛选";
        public override string Category => "预处理";

        /// <summary>参数对象，PropertyGrid 直接绑定它。</summary>
        public Feature P { get; set; } = new Feature { FeatureName = "area", Operation = "and", Min = 50, Max = 9999999 };

        public override void Execute(VisionContext ctx)
        {
            var inKey = string.IsNullOrEmpty(P.InputRegion) ? "connections" : P.InputRegion;
            var region = ctx.Get(inKey)
                ?? throw new InvalidOperationException("特征筛选缺少输入区域：" + inKey);

            // 与现有逻辑一致：min 不大于 max，负数归零
            double min = P.Min < 0 ? 0 : P.Min;
            double max = P.Max < 0 ? 0 : P.Max;
            if (min > max) min = max;

            HObject sel;
            if (!string.IsNullOrEmpty(P.Feature2Name))
            {
                // 双特征（如 area + circularity）
                double min2 = P.Feature2Min, max2 = P.Feature2Max;
                if (min2 > max2) min2 = max2;
                HOperatorSet.SelectShape(region, out sel,
                    new HTuple(new[] { P.FeatureName, P.Feature2Name }), P.Operation,
                    new HTuple(new double[] { min, min2 }),
                    new HTuple(new double[] { max, max2 }));
            }
            else
            {
                HOperatorSet.SelectShape(region, out sel, P.FeatureName, P.Operation, min, max);
            }

            var outKey = string.IsNullOrEmpty(P.OutputRegion) ? "selectedRegions" : P.OutputRegion;
            ctx.Set(outKey, sel);
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<Feature>(json) ?? new Feature();
        }
        public override void Reset() => P = new Feature { FeatureName = "area", Operation = "and", Min = 50, Max = 9999999 };
    }

    /// <summary>形态学节点：替代原 BtnOpening_Click（FillUp + OpeningCircle + ShapeTrans），复用 attrs.Radius。</summary>
    public sealed class StepMorph : StepBase
    {
        public override string NodeId => "Morph";
        public override string DisplayName => "形态学处理";
        public override string Category => "预处理";

        public Radius P { get; set; } = new Radius { RadiusValue = 10.5 };

        public override void Execute(VisionContext ctx)
        {
            var sel = ctx.Get("selectedRegions")
                ?? throw new InvalidOperationException("形态学缺少 selectedRegions");
            HOperatorSet.FillUp(sel, out HObject filled);
            try
            {
                HOperatorSet.OpeningCircle(filled, out HObject opened, P.RadiusValue);
                try
                {
                    HOperatorSet.ShapeTrans(opened, out HObject rect, "rectangle2");
                    ctx.Set("regionOpening", rect);
                }
                finally { opened.Dispose(); }
            }
            finally { filled.Dispose(); }
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<Radius>(json) ?? new Radius();
        }
        public override void Reset() => P = new Radius { RadiusValue = 10.5 };
    }

    /// <summary>仿射摆正节点：替代原 BtnVector_Click，自动判断是否翻转 180°。</summary>
    public sealed class StepAlign : StepBase
    {
        public override string NodeId => "Align";
        public override string DisplayName => "反射变换";
        public override string Category => "定位";

        public override void Execute(VisionContext ctx)
        {
            var gray = ctx.Get("gray") ?? ctx.Image
                ?? throw new InvalidOperationException("仿射变换缺少图像");
            var region = ctx.Get("regionOpening")
                ?? throw new InvalidOperationException("仿射变换缺少 regionOpening");

            HOperatorSet.AreaCenter(region, out HTuple area, out HTuple row, out HTuple col);
            HOperatorSet.OrientationRegion(region, out HTuple phi);

            // 角度绝对值大于 90° 视为颠倒，目标角度设 180°
            double targetAngle = Math.Abs(phi.D) > Math.PI / 2 ? Math.PI : 0;

            HOperatorSet.VectorAngleToRigid(row, col, phi, row, col, targetAngle, out HTuple homMat2D);
            HOperatorSet.AffineTransImage(gray, out HObject imgAffine, homMat2D, "constant", "false");
            HOperatorSet.AffineTransRegion(region, out HObject regAffine, homMat2D, "nearest_neighbor");

            ctx.Set("affineImage", imgAffine);
            ctx.Set("affineRegion", regAffine);
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }

    /// <summary>抠图节点：替代原 BtnReduce_Click（ReduceDomain + CropDomain）。</summary>
    public sealed class StepCrop : StepBase
    {
        public override string NodeId => "Crop";
        public override string DisplayName => "提取目标区域";
        public override string Category => "预处理";

        public override void Execute(VisionContext ctx)
        {
            var img = ctx.Get("affineImage")
                ?? throw new InvalidOperationException("抠图缺少 affineImage");
            var reg = ctx.Get("affineRegion")
                ?? throw new InvalidOperationException("抠图缺少 affineRegion");

            HOperatorSet.ReduceDomain(img, reg, out HObject reduced);
            try
            {
                HOperatorSet.CropDomain(reduced, out HObject crop);
                ctx.Set("cropImage", crop);
            }
            finally { reduced.Dispose(); }
        }

        public override string SaveParam() => "{}";
        public override void LoadParam(string json) { }
    }
}
