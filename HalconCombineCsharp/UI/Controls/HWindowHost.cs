#nullable disable
using System;
using HalconDotNet;

namespace HalconCombineCsharp.UI.Controls
{
    /// <summary>
    /// Halcon 显示封装：全局只 new 一次，Tab 切换不重建。
    /// 支持叠加信息层（配方/序号/帧率）与中心十字。
    /// </summary>
    public class HWindowHost
    {
        private readonly HSmartWindowControl _ctrl;
        private readonly object _lock = new object();

        public HWindowHost(HSmartWindowControl ctrl) { _ctrl = ctrl; }

        public HWindow Window => _ctrl.HalconWindow;

        /// <summary>显示主图；可选在左上/右下叠加信息文字，并画中心十字。</summary>
        public void ShowImage(HObject img, string topLeft = null, string bottomRight = null)
        {
            lock (_lock)
            {
                Window.ClearWindow();
                if (img == null) return;
                Window.DispObj(img);
                _ctrl.SetFullImagePart();

                try
                {
                    HOperatorSet.GetImageSize(img, out HTuple w, out HTuple h);
                    double W = w.D, H = h.D;
                    Window.SetColor("white");
                    HOperatorSet.DispCross(Window, H * 0.5, W * 0.5, Math.Min(W, H) * 0.06, 0);
                    if (!string.IsNullOrEmpty(topLeft))
                        HOperatorSet.DispText(Window, topLeft, "image", 14, 14, "white", "box", "false");
                    if (!string.IsNullOrEmpty(bottomRight))
                        HOperatorSet.DispText(Window, bottomRight, "image", H * 0.92, W * 0.45, "white", "box", "false");
                }
                catch { /* 叠加绘制失败不影响主图显示 */ }
            }
        }

        /// <summary>显示主图 + 叠加区域（如缺陷区域红色）+ 叠加信息层 + 中心十字。</summary>
        public void ShowImageWithOverlay(HObject img, HObject overlay, string color, string topLeft, string bottomRight)
        {
            lock (_lock)
            {
                Window.ClearWindow();
                if (img != null) { Window.DispObj(img); _ctrl.SetFullImagePart(); }
                if (overlay != null) { Window.SetColor(color ?? "red"); Window.DispObj(overlay); }
                try
                {
                    if (img != null)
                    {
                        HOperatorSet.GetImageSize(img, out HTuple w, out HTuple h);
                        double W = w.D, H = h.D;
                        Window.SetColor("white");
                        HOperatorSet.DispCross(Window, H * 0.5, W * 0.5, Math.Min(W, H) * 0.06, 0);
                        if (!string.IsNullOrEmpty(topLeft))
                            HOperatorSet.DispText(Window, topLeft, "image", 14, 14, "white", "box", "false");
                        if (!string.IsNullOrEmpty(bottomRight))
                            HOperatorSet.DispText(Window, bottomRight, "image", H * 0.92, W * 0.45, "white", "box", "false");
                    }
                }
                catch { }
            }
        }

        public void Clear()
        {
            lock (_lock) Window.ClearWindow();
        }

        public void ShowWithOverlay(HObject baseImg, HObject overlay, string color)
        {
            lock (_lock)
            {
                Window.ClearWindow();
                if (baseImg != null) Window.DispObj(baseImg);
                if (overlay != null)
                {
                    Window.SetColor(color ?? "green");
                    Window.DispObj(overlay);
                }
                _ctrl.SetFullImagePart();
            }
        }

        public void DrawCross(double row, double col, bool ok, double size = 30)
        {
            lock (_lock)
            {
                Window.SetColor(ok ? "green" : "red");
                HOperatorSet.DispCross(Window, row, col, size, 0);
            }
        }
    }
}
