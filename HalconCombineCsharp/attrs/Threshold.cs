using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalconCombineCsharp.attrs
{
    public class Threshold
    {
        //最小灰度值
        [Category("二值化属性")]
        //[DisplayName("最小灰度值")]
        public double MinGray { get; set; }
        //最大灰度值
        [Category("二值化属性")]
        //[DisplayName("最大灰度值")]
        public double MaxGray { get; set; }

        // ---------- 端口 key（默认沿用旧 key，保证旧配方兼容） ----------
        [Category("端口")]
        [Description("输入图像 key；留空默认 gray")]
        public string InputImage { get; set; } = "gray";

        [Category("端口")]
        [Description("输出区域 key；留空默认 thRegions")]
        public string OutputRegion { get; set; } = "thRegions";
    }
}
