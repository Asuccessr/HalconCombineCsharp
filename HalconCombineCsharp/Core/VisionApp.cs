#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using HalconCombineCsharp.Algorithm;
using HalconCombineCsharp.Devices;
using HalconCombineCsharp.Infra;

namespace HalconCombineCsharp.Core
{
    /// <summary>
    /// 应用级单例状态：把配方、引擎、相机、检测服务、统计串起来，供各页面共享。
    /// 页面只依赖它，不各自 new 服务，保证全局唯一。
    /// </summary>
    public class VisionApp
    {
        public RecipeService Recipes { get; } = new RecipeService();
        public RecipeEngine Engine { get; } = new RecipeEngine();
        public StatsService Stats { get; } = new StatsService();
        public ICamera Camera { get; } = new FileCamera();
        public InspectionService Inspection { get; }

        public RecipeModel Current { get; private set; }
        public CalibInfo Calib { get; private set; }

        /// <summary>配方切换后触发，供页面刷新。</summary>
        public event Action RecipeChanged;

        public VisionApp()
        {
            Inspection = new InspectionService(Camera, Engine, Stats);
            Recipes.EnsureDefault();
        }

        /// <summary>切换配方：先停检测，加载 JSON，重建链路，通知页面。</summary>
        public void LoadRecipe(string name)
        {
            if (Inspection.IsRunning) Inspection.Stop();
            var r = Recipes.Load(name);
            Current = r;
            Calib = TryLoadCalib(r.Calib);
            Inspection.UseRecipe(r, Calib);
            RecipeChanged?.Invoke();
        }

        /// <summary>标定文件加载（M5 完善）。当前无文件返回 null，坐标转换节点会据此跳过/报错。</summary>
        private CalibInfo TryLoadCalib(CalibCfg cfg)
        {
            return null;
        }

        /// <summary>读取当前配方里 ShapeMatch 节点的模板路径，返回解析后的绝对路径；exists 表示文件是否存在。无节点返回 null。</summary>
        public string GetShapeModelPath(out bool exists)
        {
            exists = false;
            var cfg = Current?.Steps?.FirstOrDefault(s => s.NodeId == "ShapeMatch");
            if (cfg == null) return null;

            string mp = null;
            try
            {
                if (cfg.Param.ValueKind != JsonValueKind.Undefined)
                {
                    var node = JsonNode.Parse(cfg.Param.GetRawText()) as JsonObject;
                    mp = node?["ModelPath"]?.GetValue<string>();
                }
            }
            catch { }
            if (string.IsNullOrEmpty(mp)) return "";

            var abs = Path.IsPathRooted(mp) ? mp : Path.Combine(AppContext.BaseDirectory, mp);
            exists = File.Exists(abs);
            return abs;
        }

        /// <summary>把模板路径写回当前配方的 ShapeMatch 节点，保存并重新应用到引擎（调试→在线同步的关键）。</summary>
        public bool SetShapeModelPath(string modelPath, out string message)
        {
            if (Current == null) { message = "未加载配方"; return false; }
            var cfg = Current.Steps.FirstOrDefault(s => s.NodeId == "ShapeMatch");
            if (cfg == null) { message = "当前配方不含模板匹配节点，请先添加或切换配方"; return false; }

            try
            {
                JsonObject node = cfg.Param.ValueKind == JsonValueKind.Undefined
                    ? new JsonObject()
                    : (JsonNode.Parse(cfg.Param.GetRawText()) as JsonObject ?? new JsonObject());
                node["ModelPath"] = modelPath;
                cfg.Param = JsonSerializer.SerializeToElement((JsonNode)node);
            }
            catch (Exception ex) { message = "写入参数失败：" + ex.Message; return false; }

            Recipes.Save(Current);
            if (Inspection.IsRunning) Inspection.Stop();
            Inspection.UseRecipe(Current, Calib);
            RecipeChanged?.Invoke();
            message = $"配方「{Current.RecipeName}」已更新模板";
            return true;
        }

        /// <summary>把调试页各节点参数整组写回当前配方（按 NodeId 匹配），保存并应用。count=命中节点数。</summary>
        public bool WriteRecipeParams(IDictionary<string, string> nodeParams, out int count, out string message)
        {
            count = 0;
            if (Current == null) { message = "未加载配方"; return false; }

            foreach (var cfg in Current.Steps)
            {
                if (cfg?.NodeId == null) continue;
                if (!nodeParams.TryGetValue(cfg.NodeId, out var json)) continue;
                try
                {
                    using (var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json))
                        cfg.Param = doc.RootElement.Clone();
                    count++;
                }
                catch { }
            }

            Recipes.Save(Current);
            if (Inspection.IsRunning) Inspection.Stop();
            Inspection.UseRecipe(Current, Calib);
            RecipeChanged?.Invoke();
            message = $"已写入 {count} 个节点参数";
            return true;
        }

        /// <summary>按顺序把引擎当前链路(Engine.Chain)的参数写回当前配方对应节点并保存/应用。</summary>
        public int SaveChainParams()
        {
            if (Current == null) return 0;
            var sorted = Current.Steps.OrderBy(s => s.Order).ToList();
            var chain = Engine.Chain;
            int n = Math.Min(sorted.Count, chain.Count);
            for (int i = 0; i < n; i++)
            {
                try
                {
                    var json = chain[i].SaveParam() ?? "{}";
                    using (var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json))
                        sorted[i].Param = doc.RootElement.Clone();
                }
                catch { }
            }
            Recipes.Save(Current);
            if (Inspection.IsRunning) Inspection.Stop();
            Inspection.UseRecipe(Current, Calib);
            RecipeChanged?.Invoke();
            return n;
        }

        public void Shutdown()
        {
            try { Inspection.Stop(); } catch { }
            try { Camera?.Dispose(); } catch { }
        }
    }
}
