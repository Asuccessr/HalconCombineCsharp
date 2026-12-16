#nullable disable
using System;
using HalconDotNet;

namespace HalconCombineCsharp.Devices
{
    /// <summary>触发模式。</summary>
    public enum TriggerMode { Continuous, Soft, Hard }

    /// <summary>采集超时专用异常（上层据此报警，而非当作崩溃）。</summary>
    public class CameraTimeoutException : Exception
    {
        public CameraTimeoutException(string msg) : base(msg) { }
    }

    /// <summary>
    /// 相机抽象：上层不感知品牌（海康/Basler 各自实现）。
    /// GrabImage 返回新 HObject，由流水线（VisionContext）负责释放。
    /// </summary>
    public interface ICamera : IDisposable
    {
        bool IsConnected { get; }
        bool Open(string sn);
        void Close();
        HObject GrabImage(int timeoutMs);   // 超时抛 CameraTimeoutException
        void SetExposure(double us);
        void SetGain(double db);
        void SetTriggerMode(TriggerMode mode);

        /// <summary>断线回调，供上层重连/报警。</summary>
        event Action<string> Disconnected;
    }
}
