#nullable disable
using System;
using System.IO;

namespace HalconCombineCsharp.Infra
{
    /// <summary>
    /// 统一路径配置。要改模板存放目录，只改这里一处即可。
    /// - 加载模板对话框默认打开这个目录；
    /// - 训练模板默认保存到这个目录。
    /// </summary>
    public static class AppPaths
    {
        // ★ 你的模板存放目录（沿用原工程路径）。若不对，改这一行即可。
        private const string ConfiguredModelDir = @"E:\HALCON-24.11-Progress-Steady\Model\";

        private static string _modelDir;

        /// <summary>模板目录：优先用配置路径；不存在则回退到 exe\model 并自动创建。</summary>
        public static string ModelDir
        {
            get
            {
                if (!string.IsNullOrEmpty(_modelDir)) return _modelDir;
                if (Directory.Exists(ConfiguredModelDir)) { _modelDir = ConfiguredModelDir; return _modelDir; }

                var local = Path.Combine(AppContext.BaseDirectory, "model");
                try { Directory.CreateDirectory(local); } catch { }
                _modelDir = local;
                return _modelDir;
            }
            set { _modelDir = value; }
        }
    }
}
