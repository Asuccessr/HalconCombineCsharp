#nullable disable
using System;
using System.IO;
using System.Text.Json;
using HalconDotNet;

namespace HalconCombineCsharp.Algorithm.Steps
{
    /// <summary>形状匹配参数。</summary>
    public class ShapeMatchParam
    {
        public string ModelPath { get; set; } = "";
        public double MinScore { get; set; } = 0.75;
        public int NumMatches { get; set; } = 1;
        public double AngleStart { get; set; } = -3.1416;
        public double AngleExtent { get; set; } = 6.2832;
        public double TplLen1 { get; set; } = 0;   // 模板半宽（训练时记录，用于画框）
        public double TplLen2 { get; set; } = 0;   // 模板半高
    }

    /// <summary>
    /// 形状匹配节点：替代原 executMatch_Click。
    /// 模型句柄由本节点持有，Release() 时清理；位姿写入 ctx.Pose。
    /// </summary>
    public sealed class StepShapeMatch : StepBase
    {
        public override string NodeId => "ShapeMatch";
        public override string DisplayName => "模板匹配";
        public override string Category => "定位";

        /// <summary>参数对象，PropertyGrid 直接绑定它。</summary>
        public ShapeMatchParam P { get; set; } = new ShapeMatchParam();

        private HTuple _modelId;          // 模型句柄，延迟加载

        public override void Execute(VisionContext ctx)
        {
            EnsureModel();
            var src = ctx.Get("gray") ?? ctx.Image
                ?? throw new InvalidOperationException("模板匹配缺少图像");

            // 单通道化：彩色临时转灰度，单通道直接用，避免误释放 ctx 持有的对象
            HOperatorSet.CountChannels(src, out HTuple ch);
            HObject input = src, tmp = null;
            if (ch[0].I == 3) { HOperatorSet.Rgb1ToGray(src, out tmp); input = tmp; }

            try
            {
                HOperatorSet.FindShapeModel(input, _modelId,
                    P.AngleStart, P.AngleExtent, P.MinScore, P.NumMatches,
                    0, "interpolation", 0, 0.7,
                    out HTuple rows, out HTuple cols, out HTuple angs, out HTuple scores);

                var res = new StepResult { NodeId = NodeId, Count = scores.TupleLength() };
                for (int i = 0; i < scores.TupleLength(); i++)
                    res.Targets.Add(new TargetInfo
                    {
                        Row = rows[i].D, Col = cols[i].D, Phi = angs[i].D, Score = scores[i].D
                    });

                if (scores.TupleLength() > 0)
                {
                    res.MatchScore = scores[0].D;
                    ctx.Pose.Row = rows[0].D; ctx.Pose.Col = cols[0].D; ctx.Pose.Phi = angs[0].D;
                    ctx.Pose.Len1 = P.TplLen1; ctx.Pose.Len2 = P.TplLen2;
                    ctx.Pose.Source = PoseSource.FromShapeMatch; ctx.Pose.Valid = true;
                }
                ctx.Results[NodeId] = res;
            }
            finally { tmp?.Dispose(); }
        }

        /// <summary>首次执行时加载模板；文件缺失早报错。</summary>
        private void EnsureModel()
        {
            if (_modelId != null) return;
            var path = ResolvePath(P.ModelPath);
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                throw new FileNotFoundException("模板不存在，请先训练或加载模板", path);
            HOperatorSet.ReadShapeModel(path, out _modelId);
            LoadCompanionSize(path);
        }

        /// <summary>从同名 .txt 恢复模板半宽/半高（.shm 内部不保存训练 ROI 尺寸）。</summary>
        private void LoadCompanionSize(string shmPath)
        {
            var txt = Path.ChangeExtension(shmPath, ".txt");
            if (!File.Exists(txt)) return;
            var lines = File.ReadAllLines(txt);
            if (lines.Length >= 2 &&
                double.TryParse(lines[0], out var l1) && double.TryParse(lines[1], out var l2))
            {
                P.TplLen1 = l1; P.TplLen2 = l2;
            }
        }

        /// <summary>手动加载模板（对应原 loadTemplate_Click）。</summary>
        public void LoadModel(string path)
        {
            Release();
            P.ModelPath = path;
            EnsureModel();
        }

        /// <summary>
        /// 训练模板（对应原 TrainTemplate_Click）：裁剪→创建→保存 .shm→写伴生 .txt→持句柄。
        /// </summary>
        public void Train(HObject image, HTuple row, HTuple col, HTuple phi,
                          HTuple len1, HTuple len2, string savePath)
        {
            HOperatorSet.CountChannels(image, out HTuple ch);
            HObject gray = image, tmp = null;
            if (ch[0].I == 3) { HOperatorSet.Rgb1ToGray(image, out tmp); gray = tmp; }

            HObject tpl = null;
            try
            {
                HOperatorSet.CropRectangle2(gray, out tpl, row, col, phi, len1, len2,
                                            "true", "nearest_neighbor");
                Release();   // 释放旧模型句柄
                HOperatorSet.CreateShapeModel(tpl, 3, -3.1416, 6.2832, "auto", "none",
                                              "use_polarity", 15, 10, out _modelId);

                var dir = Path.GetDirectoryName(savePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                HOperatorSet.WriteShapeModel(_modelId, savePath);
                File.WriteAllLines(Path.ChangeExtension(savePath, ".txt"),
                    new[] { len1[0].D.ToString("F6"), len2[0].D.ToString("F6") });

                P.ModelPath = savePath;
                P.TplLen1 = len1[0].D; P.TplLen2 = len2[0].D;
            }
            finally
            {
                tpl?.Dispose();
                tmp?.Dispose();
            }
        }

        private static string ResolvePath(string p)
        {
            if (string.IsNullOrEmpty(p)) return p;
            return Path.IsPathRooted(p) ? p : Path.Combine(AppContext.BaseDirectory, p);
        }

        public override string SaveParam() => JsonSerializer.Serialize(P);
        public override void LoadParam(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
                P = JsonSerializer.Deserialize<ShapeMatchParam>(json) ?? new ShapeMatchParam();
        }
        public override void Reset() => P = new ShapeMatchParam();

        /// <summary>释放模型句柄（对应原 ClearShapeModel）。</summary>
        public override void Release()
        {
            if (_modelId != null)
            {
                HOperatorSet.ClearShapeModel(_modelId);
                _modelId = null;
            }
        }
    }
}
