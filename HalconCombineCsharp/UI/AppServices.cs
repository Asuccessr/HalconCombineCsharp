#nullable disable
using HalconCombineCsharp.Core;
using HalconCombineCsharp.UI.Controls;

namespace HalconCombineCsharp.UI
{
    /// <summary>
    /// 轻量服务定位器：给设计器创建的无参 UserControl 提供共享依赖
    /// （同一个 VisionApp、同一对常驻 Halcon 图像窗）。
    /// MainForm 在初始化后写入，页面在 OnLoad 时读取。
    /// </summary>
    public static class AppServices
    {
        public static VisionApp App;
        public static HWindowHost Source;
        public static HWindowHost Result;
    }
}
