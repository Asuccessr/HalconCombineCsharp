#nullable disable
using System;
using System.Linq;
using System.Text.Json;
using HalconDotNet;
using HalconCombineCsharp.tools;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>Blob 节点：几乎零改动复用现有 tools/BlobDetects.RunBlob 与 Model/BlobParam。</summary>
    public sealed class StepBlob : StepBase
    {
        public override string NodeId => "BlobAnalyze";
        public override string DisplayName => "Blob 分析";
        public override string Category => "检测";

        /// <summary>参数对象，PropertyGrid 直接绑定它。</summary>
        public BlobParam P { get; set; } = new BlobParam();

        private readonly BlobDetects _tool = new BlobDetects();   // 复用现有工具类

        public override void Execute(VisionContext ctx)
        {
            var gray = ctx.Get("gray") ?? ctx.Image
                ?? throw new InvalidOperationException("Blob 缺少灰度图");

            // 与现有 GetRegionForBlob 一致：按优先级挑选可用区域
            var region = ctx.Get("affineRegion") ?? ctx.Get("selectedRegions")
                         ?? ctx.Get("regionOpening") ?? ctx.Get("thRegions")
                         ?? throw new InvalidOperationException("Blob 缺少输入区域");

            // 空区域直接返回，避免后续 Union1/SelectShape 在空对象上抛异常
            HOperatorSet.CountObj(region, out HTuple regionCount);
            if (regionCount.I == 0)
            {
                HOperatorSet.GenEmptyObj(out HObject emptyReg);
                ctx.Set("blobOkRegion", emptyReg);
                ctx.Results[NodeId] = new StepResult { NodeId = NodeId, Count = 0 };
                return;
            }

            // 直接调用现有 RunBlob（内部已做形态学/连通域/特征判定）
            var list = _tool.RunBlob(gray, region, P, out HObject okUnion);
            ctx.Set("blobOkRegion", okUnion);            // 合格合并区域（绿色轮廓）

            var res = new StepResult { NodeId = NodeId, Count = list.Count };
            foreach (var it in list)
                res.Targets.Add(new TargetInfo { Row = it.Row, Col = it.Col, Phi = it.Phi });

            // 数量判定（ExpectedMax>=0 才启用）
            if (P.ExpectedMax >= 0)
                res.Measures.Add(new MeasureItem
                {
                    Name = "数量", Value = list.Count, Lower = P.ExpectedMin, Upper = P.ExpectedMax
                });
            // NG 个数判定（AllowedNg>=0 才启用）
            if (P.AllowedNg >= 0)
            {
                int ng = list.Count(x => x.IsNG == "NG");
                res.Measures.Add(new MeasureItem
                {
                    Name = "BlobNG数", Value = ng, Lower = 0, Upper = P.AllowedNg
                });
            }
            ctx.Results[NodeId] = res;

            // 首个 OK 目标作为位姿来源（替代原 firstOk 写 _pose* 的逻辑）
            var first = list.FirstOrDefault(x => x.IsNG == "OK");
            if (first != null)
            {
                ctx.Pose.Row = first.Row; ctx.Pose.Col = first.Col; ctx.Pose.Phi = first.Phi;
                ctx.Pose.Source = PoseSource.FromBlob; ctx.Pose.Valid = true;
            }
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<BlobParam>(json) ?? new BlobParam();
        }
        public override void Reset() => P = new BlobParam();
    }
}
