#nullable disable
using System;

namespace HalconCombineCsharp.Algorithm
{
    /// <summary>
    /// 算法节点统一接口：所有算子（灰度/二值/Blob/匹配/测量…）都必须实现。
    /// 设计目标：可开关、可排序、参数可序列化、句柄生命周期可控，
    /// 从而由"配方"在运行时动态编排，一套程序适配多场景。
    /// </summary>
    public interface IAlgorithmStep
    {
        string NodeId { get; }            // 唯一标识，如 "Binarize"，用于配方与工厂注册
        string DisplayName { get; }       // 中文显示名，如 "二值化"
        string Category { get; }          // 分组：预处理 / 定位 / 测量 / 输出
        bool IsEnabled { get; set; }      // 是否启用（对应 Tab2 勾选框）
        int Order { get; set; }           // 执行顺序（对应上移/下移）

        void Execute(VisionContext ctx);  // 核心：读 ctx 的图像/区域，把结果写回 ctx
        string SaveParam();               // 参数序列化为 JSON（落进配方文件）
        void LoadParam(string json);      // 从配方恢复参数
        void Reset();                     // 恢复默认参数
        void Release();                   // 释放本节点持有的非托管句柄（模型/卡尺句柄等）
    }
}
