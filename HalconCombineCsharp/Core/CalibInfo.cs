#nullable disable
using System;
using System.IO;
using System.Text;
using HalconDotNet;

namespace HalconCombineCsharp.Core
{
    /// <summary>
    /// 标定信息：像素↔机械坐标的唯一入口，禁止各处零散手算。
    /// HomMat2D 为 3×3 齐次矩阵（HTuple 长度 9）。
    /// </summary>
    public class CalibInfo
    {
        public HTuple HomMat2D;          // 3x3 齐次矩阵
        public double ResidualMm;        // 标定残差
        public string CameraSn = "";     // 校验用：相机 SN
        public string LensModel = "";    // 校验用：镜头型号

        public bool IsValid => HomMat2D != null && HomMat2D.TupleLength() == 9;

        /// <summary>像素 → 机械坐标（px=列/图像x，py=行/图像y）。</summary>
        public void PixelToMechanical(double px, double py, out double mx, out double my)
        {
            if (!IsValid) throw new InvalidOperationException("标定矩阵无效，无法坐标转换");
            HOperatorSet.AffineTransPoint2d(HomMat2D, px, py, out HTuple qx, out HTuple qy);
            mx = qx.D; my = qy.D;
        }

        /// <summary>用 9 组对应点构建标定矩阵并计算残差（vector_to_hom_mat2d）。</summary>
        public static CalibInfo BuildNinePoint(double[] px, double[] py, double[] mx, double[] my)
        {
            if (px == null || px.Length < 3)
                throw new ArgumentException("九点标定至少需要 3 组点（推荐 9 组）");

            HOperatorSet.VectorToHomMat2d(new HTuple(px), new HTuple(py),
                                          new HTuple(mx), new HTuple(my), out HTuple mat);

            var c = new CalibInfo { HomMat2D = mat };
            double sum = 0;
            for (int i = 0; i < px.Length; i++)
            {
                c.PixelToMechanical(px[i], py[i], out double ex, out double ey);
                sum += (ex - mx[i]) * (ex - mx[i]) + (ey - my[i]) * (ey - my[i]);
            }
            c.ResidualMm = Math.Sqrt(sum / px.Length);
            return c;
        }

        // 简单的文本格式落盘（残差 / SN / 镜头 / 9 个矩阵元素），便于人工核对
        // .cal 文件与相机 SN 绑定，加载时应校验，防止换镜头还用旧标定。
    }
}
