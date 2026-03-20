using System;
using System.Drawing;

namespace Hnbc.DSMain.Views.OCRVision
{
    public delegate void CameraReadyHandler();
    public delegate void CameraLostHandler();
    public delegate void CameraAcquireCompletedHandler1(Boolean isColor, int width, int height, byte[] imgData, int acquireTime, int imageCount, string CamName);
    //public delegate void CameraAcquireCompletedHandler_Cog(ICogImage img, string CamName);
    public delegate void CameraLiveHandler();
    public delegate void CameraOpenedHandler(bool isColor, int width, int height);
    public delegate void CameraClosedHandler();

    public enum CameraTriggerMode
    {
        Off = 0,
        On = 1
    }

    public abstract class ICamera
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 网口相机IP
        /// </summary>
        string Ip { get; set; }
        /// <summary>
        /// 相机SN
        /// </summary>
        string SerialNumber { get; set; }
        /// <summary>
        /// 取图超时 退出
        /// </summary>
        int TimeOut { get; set; }
        /// <summary>
        /// 图片缓存
        /// </summary>
        int ImageBufferNum { get; set; }

        /// <summary>
        /// 康耐视是 图片类型 CIS用
        /// </summary>
        //ICogImage Image_Cog { get; }

        /// <summary>
        /// 判断相机是否在线
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 通过相机名 加载相机
        /// </summary>
        /// <param name="iName"></param>
        public abstract void ConnectCamera(string iName);

        /// <summary>
        /// 相机注销
        /// </summary>
        public abstract void DestroyCamera();
        /// <summary>
        /// 停止采集
        /// </summary>
        public abstract void StopAcquisition();

        /// <summary>
        /// 设置相机软触发
        /// </summary>
        public abstract void SetSoftwareTrigger();
        /// <summary>
        /// 设置相机硬触发
        /// </summary>
        public abstract void SetExternTrigger();
        /// <summary>
        /// 设置相机曝光时间
        /// </summary>
        /// <param name="value"></param>
        public abstract void SetExposureTime(long value);
        /// <summary>
        /// 设置相机增益
        /// </summary>
        /// <param name="value"></param>
        public abstract void SetGain(double value);
        /// <summary>
        /// 设置相机伽马值
        /// </summary>
        /// <param name="value"></param>
        public abstract void SetGamma(double value);
        /// <summary>
        /// 获取相机曝光值
        /// </summary>
        /// <returns></returns>
        public abstract long GetExposureTime();
        /// <summary>
        /// 获取 相机最大最小曝光值
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public abstract void GetMinMaxExposureTime(out long min, out long max);
        /// <summary>
        /// 获取相机增益
        /// </summary>
        /// <returns></returns>
        public abstract double GetGain();
        /// <summary>
        /// 获取相机最大 最小增益
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public abstract void GetMinMaxGain(out double min, out double max);
        /// <summary>
        /// 获取相机伽马值
        /// </summary>
        /// <returns></returns>
        public abstract double GetGamma();
        /// <summary>
        /// 获取相机最大最小伽马值
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public abstract void GetMinMaxGamma(out double min, out double max);
        /// <summary>
        /// 相机取 一张图
        /// </summary>
        /// <param name="triggerMode"></param>
        public abstract void AcquireOneImage_CallBack(CameraTriggerMode triggerMode = CameraTriggerMode.Off);
        /// <summary>
        /// 相机是实时取图
        /// </summary>
        /// <param name="triggerMode"></param>
        public abstract void AcquireContinuousImage_CallBack(CameraTriggerMode triggerMode = CameraTriggerMode.Off);

        public abstract void AcquireOneImage_Wait(out bool color, out int width, out int height, out int stride, out byte[] data, out int _acquisitionTime, out int _imageCount, CameraTriggerMode triggerMode = CameraTriggerMode.Off);
        public abstract void AcquireOneImage_Wait(CameraTriggerMode triggerMode = CameraTriggerMode.Off);
        /// <summary>
        /// 相机从本地加载设置
        /// </summary>
        /// <param name="path"></param>
        public abstract void LoadSetting(string path);
        /// <summary>
        /// 相机保存设置到本地
        /// </summary>
        /// <param name="path"></param>
        public abstract void SaveSetting(string path);

        //public abstract event CameraAcquireCompletedHandler1 OnAcquireCompleted1;
        ///// <summary>
        ///// CIS 取图回调
        ///// </summary>
        //public abstract event CameraAcquireCompletedHandler_Cog OnAcquireCompleted_Cog;


        /// <summary>
        /// 
        /// </summary>
        public event CameraReadyHandler OnCamReady;
        /// <summary>
        /// 相机掉线事件
        /// </summary>
        public event CameraLostHandler OnCamLost;
        /// <summary>
        /// 相机实时事件
        /// </summary>
        public event CameraLiveHandler OnLiveImage;
        /// <summary>
        /// 相机打开事件
        /// </summary>
        public event CameraOpenedHandler OnCamOpened;
        /// <summary>
        /// 相机关闭时间
        /// </summary>
        public event CameraClosedHandler OnCamClosed;


        /// <summary>
        /// 是否连接
        /// </summary>
        public bool IsConneted { get; set; }
        /// <summary>
        /// 相机是否使能
        /// </summary>
        public bool IsEnabled { get; set; }
        /// <summary>
        /// 相机对应的参数
        /// </summary>
        //public CameraParams CamParams { get; set; }
        /// <summary>
        /// 采集到的图像
        /// </summary>
        //public ICogImage ResultImage { get; }
        /// <summary>
        /// 获取图像的事件-Bitmap
        /// </summary>
        public abstract event EventHandler<Bitmap> GetBmpImageByEvent;
        /// <summary>
        /// 获取图像的事件-ICogImage
        /// </summary>
        //public abstract event EventHandler<ICogImage> GetCogImageByEvent;

        ///// <summary>
        ///// 关闭相机
        ///// </summary>
        public abstract bool CloseCamera();
        /// <summary>
        /// 设置图片类型
        /// </summary>

        public abstract void SetPixelFormat();
        /// <summary>
        ///  拍一张图片
        /// </summary>
        public abstract Bitmap ReadImage();


        ///// <summary>
        ///// 设置相机参数
        ///// </summary>
        ///// <param name="camParams">相机参数，如果参数为空,默认读取文件中的参数</param>
        ///// <returns></returns>
        //public abstract CameraOperateResult SetCameraParams(CameraParams camParams = null);
        ///// <summary>
        ///// 获得相机参数
        ///// </summary>
        ///// <returns>数据存放在Content中</returns>
        //public abstract CameraOperateResult GetCameraParams();
        ///// <summary>
        ///// 打开相机使能,开始采集
        ///// </summary>
        //public abstract CameraOperateResult AcquisitionStart();
        ///// <summary>
        ///// 关闭相机使能，停止采集
        ///// </summary>
        //public abstract CameraOperateResult AcquisitionStop();
        ///// <summary>
        ///// 软触发
        ///// </summary>
        ///// <param name="timeout"></param>
        //public abstract CameraOperateResult SoftTrigger(int timeout = 100);
        ///// <summary>
        ///// 设置触发模式与触发源
        ///// </summary>
        ///// <param name="isOpen">软触发模式打开</param>
        ///// <param name="triggerSource">设置触发源头，软触发：soft-7,硬触发：line0-3:0,1,2,3 实时 4 </param>
        ///// <returns></returns>
        //public abstract CameraOperateResult SetTriggerMode(bool isOpen, uint triggerSource = 0);
        ///// <summary>
        ///// 释放相机资源，销毁句柄
        ///// </summary>
        //public abstract CameraOperateResult DisposeCamera();
    }
}
