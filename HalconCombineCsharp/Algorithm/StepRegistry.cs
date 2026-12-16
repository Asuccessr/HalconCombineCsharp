#nullable disable
using System;
using System.Collections.Generic;
using HalconCombineCsharp.Algorithm.Steps;

namespace HalconCombineCsharp.Algorithm
{
    /// <summary>
    /// 节点注册表：显式注册优于反射，编译期安全、无反射开销。
    /// 新增算子只需在此加一行，配方与 UI 自动识别。
    /// </summary>
    public static class StepRegistry
    {
        private static readonly Dictionary<string, Func<IAlgorithmStep>> Map =
            new Dictionary<string, Func<IAlgorithmStep>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Acquire"]        = () => new StepAcquire(),
                ["Gray"]           = () => new StepGray(),
                ["Binarize"]       = () => new StepBinarize(),
                ["Connection"]     = () => new StepConnection(),
                ["SelectShape"]    = () => new StepSelectShape(),
                ["Morph"]          = () => new StepMorph(),
                ["Align"]          = () => new StepAlign(),
                ["Crop"]           = () => new StepCrop(),
                ["BlobAnalyze"]    = () => new StepBlob(),
                ["ReduceDomain"]   = () => new StepReduceDomain(),
                ["DerivateGauss"]  = () => new StepDerivateGauss(),
                ["FillUp"]         = () => new StepFillUp(),
                ["Difference"]     = () => new StepDifference(),
                ["RegionCountJudge"] = () => new StepRegionCountJudge(),
                ["ShapeMatch"]     = () => new StepShapeMatch(),
                ["Measure"]        = () => new StepMeasure(),
                ["CalibTransform"] = () => new StepCalibTransform(),
                ["Output"]         = () => new StepOutput(),
            };

        /// <summary>按 NodeId 创建节点，未注册直接抛异常（早失败，便于发现配方写错）。</summary>
        public static IAlgorithmStep Create(string nodeId) =>
            Map.TryGetValue(nodeId, out var f)
                ? f()
                : throw new ArgumentException($"未注册的算法节点：{nodeId}");

        public static IEnumerable<string> AllIds => Map.Keys;
    }
}
