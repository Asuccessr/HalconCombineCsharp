#nullable disable
using System;
using System.IO;
using HalconDotNet;

namespace HalconCombineCsharp.Devices
{
    /// <summary>
    /// 本地图片源（离线/演示/无相机联调用），把现有 OpenFileDialog 采集行为抽象成相机。
    /// SourcePath 由 UI 选择后设置；GrabImage 每次返回独立副本，可重复采。
    /// 注意：设备层不依赖 WinForms，选文件由 UI 完成后把路径塞进来。
    /// </summary>
    public sealed class FileCamera : ICamera
    {
        public string SourcePath { get; set; }
        public bool IsConnected { get; private set; }
        public event Action<string> Disconnected;

        public bool Open(string sn)
        {
            IsConnected = true;
            if (string.IsNullOrEmpty(SourcePath) || !File.Exists(SourcePath))
                Disconnected?.Invoke("未配置图像文件");
            return true;
        }

        public void Close() => IsConnected = false;

        public HObject GrabImage(int timeoutMs)
        {
            if (!IsConnected) throw new CameraTimeoutException("相机未打开");
            if (string.IsNullOrEmpty(SourcePath) || !File.Exists(SourcePath))
                throw new CameraTimeoutException("未选择图像文件");

            using (var img = new HImage(SourcePath))   // using 确保源句柄释放
            {
                return img.CopyObj(1, -1);             // 返回独立副本交给流水线
            }
        }

        public void SetExposure(double us) { }
        public void SetGain(double db) { }
        public void SetTriggerMode(TriggerMode mode) { }
        public void Dispose() => Close();
    }
}
