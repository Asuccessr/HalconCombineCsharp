#nullable disable
using System.Collections.Generic;
using System.Text.Json;

namespace HalconCombineCsharp.Core
{
    /// <summary>配方根模型：一个配方 = 一个场景 = 一条算法链路 + 全套参数。</summary>
    public class RecipeModel
    {
        public string RecipeName { get; set; } = "未命名";
        public string Version { get; set; } = "1.0";
        public string StationDesc { get; set; } = "";
        public CameraCfg Camera { get; set; } = new CameraCfg();
        public CalibCfg Calib { get; set; } = new CalibCfg();
        public List<StepConfig> Steps { get; set; } = new List<StepConfig>();
        public OutputCfg Output { get; set; } = new OutputCfg();
    }

    /// <summary>相机配置（随配方走，不同产品可不同曝光/触发）。</summary>
    public class CameraCfg
    {
        public string Sn { get; set; } = "";
        public double Exposure { get; set; } = 5000;
        public double Gain { get; set; } = 0;
        public string TriggerMode { get; set; } = "hard"; // hard/soft
    }

    /// <summary>标定配置。</summary>
    public class CalibCfg
    {
        public string File { get; set; } = "";
        public string Type { get; set; } = "9point";
    }

    /// <summary>
    /// 单个节点配置：param 用 JsonElement 存，保证 JSON 里是"嵌套对象"而非转义字符串。
    /// 记忆点：LoadParam 时用 Param.GetRawText() 取出子 JSON。
    /// </summary>
    public class StepConfig
    {
        public string NodeId { get; set; } = "";
        public int Order { get; set; }
        public bool Enabled { get; set; } = true;
        public JsonElement Param { get; set; }
    }

    /// <summary>输出/通讯映射。</summary>
    public class OutputCfg
    {
        public string Protocol { get; set; } = "NONE";
        public string PlcOk { get; set; } = "";
        public string PlcNg { get; set; } = "";
    }
}
