#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using HalconCombineCsharp.Algorithm;

namespace HalconCombineCsharp.Core
{
    /// <summary>配方服务：负责配方文件的读写、枚举、默认配方与热切换所需的转换。</summary>
    public class RecipeService
    {
        private readonly string _dir = Path.Combine(AppContext.BaseDirectory, "recipes");

        // 中文不转义、缩进美化、属性名大小写不敏感，便于人工查看与版本管理
        private static readonly JsonSerializerOptions Opt = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string Dir => _dir;

        /// <summary>读取配方；文件不存在直接抛异常（早失败）。</summary>
        public RecipeModel Load(string name)
        {
            var path = Path.Combine(_dir, name + ".json");
            if (!File.Exists(path)) throw new FileNotFoundException("配方不存在", path);
            return JsonSerializer.Deserialize<RecipeModel>(File.ReadAllText(path), Opt)
                   ?? throw new InvalidDataException("配方解析失败");
        }

        /// <summary>保存配方（以 RecipeName 为文件名覆盖写）。</summary>
        public void Save(RecipeModel r)
        {
            Directory.CreateDirectory(_dir);
            File.WriteAllText(Path.Combine(_dir, r.RecipeName + ".json"),
                              JsonSerializer.Serialize(r, Opt));
        }

        /// <summary>列出全部配方名（去扩展名）。</summary>
        public List<string> List()
        {
            if (!Directory.Exists(_dir)) return new List<string>();
            return Directory.GetFiles(_dir, "*.json")
                            .Select(Path.GetFileNameWithoutExtension)
                            .OrderBy(x => x)
                            .ToList();
        }

        /// <summary>首次运行兜底：目录为空时写一份"仅灰度"的安全配方，保证开箱可跑。</summary>
        public void EnsureDefault()
        {
            Directory.CreateDirectory(_dir);
            if (Directory.GetFiles(_dir, "*.json").Length > 0) return;

            var r = new RecipeModel { RecipeName = "默认_灰度演示", StationDesc = "仅灰度，用于验证框架跑通" };
            r.Steps.Add(new StepConfig { NodeId = "Gray", Order = 1, Enabled = true, Param = Parse("{}") });
            Save(r);
        }

        /// <summary>把当前引擎链路"反采"成配方 Steps（保存时调用）。</summary>
        public static List<StepConfig> CaptureSteps(RecipeEngine engine)
        {
            var list = new List<StepConfig>();
            int order = 1;
            foreach (var s in engine.Chain)
            {
                list.Add(new StepConfig
                {
                    NodeId = s.NodeId,
                    Order = order++,
                    Enabled = s.IsEnabled,
                    // 把 SaveParam 的字符串再解析成 JsonElement，保证 JSON 结构干净
                    Param = Parse(s.SaveParam() ?? "{}")
                });
            }
            return list;
        }

        private static JsonElement Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) json = "{}";
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }
    }
}
