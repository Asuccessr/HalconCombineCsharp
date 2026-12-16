#nullable disable
using HalconDotNet;

namespace HalconCombineCsharp.Algorithm
{
    /// <summary>
    /// 节点抽象基类：封装通用行为，子类只关心 Execute 与参数。
    /// 减少新节点的样板代码。
    /// </summary>
    public abstract class StepBase : IAlgorithmStep
    {
        public abstract string NodeId { get; }
        public abstract string DisplayName { get; }
        public virtual string Category => "通用";
        public bool IsEnabled { get; set; } = true;
        public int Order { get; set; }

        public abstract void Execute(VisionContext ctx);
        public abstract string SaveParam();
        public abstract void LoadParam(string json);
        public virtual void Reset() { }
        public virtual void Release() { }

        /// <summary>
        /// 通道无关地转灰度：彩色图 Rgb1ToGray，单通道直接 CopyImage。
        /// 返回"新对象"，由调用方负责释放，避免误杀源图（现有代码踩过此坑）。
        /// </summary>
        protected static HObject ToGray(HObject img)
        {
            HOperatorSet.CountChannels(img, out HTuple ch);
            if (ch[0].I == 3)
            {
                HOperatorSet.Rgb1ToGray(img, out HObject gray);
                return gray;
            }
            HOperatorSet.CopyImage(img, out HObject copy);
            return copy;
        }
    }
}
