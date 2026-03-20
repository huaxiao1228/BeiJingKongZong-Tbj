using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

namespace Hnbc.DSMain.Views.OCRVision
{
    public class HKCameraSDK
    {
        // ch:枚举的相机类型 | en:TLayerType for enumerate devices
        readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
    | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;

        List<IDeviceInfo> deviceInfoList = new List<IDeviceInfo>();
        IDevice device = null;
        List<string> imageFormat = new List<string>();

        float tbExposure, tbGain, tbFrameRate;

        /// <summary>
        /// ch:是否正在取图 | en: Grabbing flag
        /// </summary>
        bool isGrabbing = false;
        /// <summary>
        /// ch:接收图像线程 | en: Receive image thread
        /// </summary>
        Thread receiveThread = null;
        /// <summary>
        /// ch:显示图像的控件句柄 | en: Control handle for image display
        /// </summary>
        IntPtr pictureBoxHandle = IntPtr.Zero;

        public HKCameraSDK()
        {
            try
            {
                var error = SDKSystem.Initialize();
                RefreshDeviceList();
            }
            catch (Exception ex)
            {
                ShowErrorMsg($"HKCameraSDK error:{ex.Message}",0);
            }
        }
        private void RefreshDeviceList()
        {
            // ch:创建设备列表 | en:Create Device List
            //cbDeviceList.Items.Clear();
            int nRet = DeviceEnumerator.EnumDevices(enumTLayerType, out deviceInfoList);
            if (nRet != MvError.MV_OK)
            {
                ShowErrorMsg("Enumerate devices fail!", nRet);
                return;
            }
            // ch:在窗体列表中显示设备名 | en:Display device name in the form list
            for (int i = 0; i < deviceInfoList.Count; i++)
            {
                IDeviceInfo deviceInfo = deviceInfoList[i];
                if (deviceInfo.UserDefinedName != "")
                {
                    //cbDeviceList.Items.Add(deviceInfo.TLayerType.ToString() + ": " + deviceInfo.UserDefinedName + " (" + deviceInfo.SerialNumber + ")");
                }
                else
                {
                    // cbDeviceList.Items.Add(deviceInfo.TLayerType.ToString() + ": " + deviceInfo.ManufacturerName + " " + deviceInfo.ModelName + " (" + deviceInfo.SerialNumber + ")");
                }
            }
            // ch:选择第一项 | en:Select the first item
            if (deviceInfoList.Count != 0)
            {
                //cbDeviceList.SelectedIndex = 0;
            }
        }
        public bool OpenMachine()
        {
            if (deviceInfoList.Count == 0)
            {
                ShowErrorMsg("No device, please select", 0);
                return false;
            }
            // ch:获取选择的设备信息 | en:Get selected device information
            IDeviceInfo deviceInfo = deviceInfoList[0];
            try
            {
                // ch:打开设备 | en:Open device
                device = DeviceFactory.CreateDevice(deviceInfo);
            }
            catch (Exception ex)
            {
                // MessageBox.Show("Create Device fail!" + ex.Message);
                return false;
            }

            int result = device.Open();
            if (result != MvError.MV_OK)
            {
                //ShowErrorMsg("Open Device fail!", result);
                return false;
            }

            //ch: 判断是否为gige设备 | en: Determine whether it is a GigE device
            if (device is IGigEDevice)
            {
                //ch: 转换为gigE设备 | en: Convert to Gige device
                IGigEDevice gigEDevice = device as IGigEDevice;

                // ch:探测网络最佳包大小(只对GigE相机有效) | en:Detection network optimal package size(It only works for the GigE camera)
                int optionPacketSize;
                result = gigEDevice.GetOptimalPacketSize(out optionPacketSize);
                if (result != MvError.MV_OK)
                {
                    ShowErrorMsg("Warning: Get Packet Size failed!", result);
                }
                else
                {
                    result = device.Parameters.SetIntValue("GevSCPSPacketSize", (long)optionPacketSize);
                    if (result != MvError.MV_OK)
                    {
                        ShowErrorMsg("Warning: Set Packet Size failed!", result);
                    }
                }
            }

            // ch:设置采集连续模式 | en:Set Continues Aquisition Mode
            device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
            device.Parameters.SetEnumValueByString("TriggerMode", "Off");
            bnGetParam_Click(null, null);
            result = device.StreamGrabber.StartGrabbing();
            if (result != MvError.MV_OK)
            {
                isGrabbing = false;
                receiveThread.Join();
                ShowErrorMsg("Start Grabbing Fail!", result);
                return false;
            }
            Console.WriteLine("相机打开完成");
            return true;
        }
        public void StopGrab()
        {
            isGrabbing = false;
            if (device != null)
            {
                // ch:停止采集 | en:Stop Grabbing
                //int result = device.StreamGrabber.StopGrabbing();
                //if (result != MvError.MV_OK)
                //{
                //    ShowErrorMsg("Stop Grabbing Fail!", result);
                //}
                device.Close();
            }
            SDKSystem.Finalize();
        }
        /// <summary>
        /// 连续触发模式
        /// </summary>
        public void ContinuesMode()
        {
            device.Parameters.SetEnumValueByString("TriggerMode", "Off");

            //cbSoftTrigger.IsEnabled = false;
            //bnTriggerExec.IsEnabled = false;
        }
        public void ReceiveThreadProcess()
        {
            IFrameOut frameOut = null;
            int result = MvError.MV_OK;

            while (true)
            {
                result = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                if (result == MvError.MV_OK)
                {
                    device.ImageRender.DisplayOneFrame(pictureBoxHandle, frameOut.Image);


                    Bitmap bitmap = new Bitmap(frameOut.Image.ToBitmap());
                    device.StreamGrabber.FreeImageBuffer(frameOut);
                }
                else
                {
                    ShowErrorMsg("error", result);
                }
            }

        }

        public Bitmap GetImage()
        {
            IFrameOut frameOut = null;
            Bitmap bitmap = null;
            int result = MvError.MV_OK;
            result = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
            if (result == MvError.MV_OK)
            {
                device.ImageRender.DisplayOneFrame(pictureBoxHandle, frameOut.Image);
                //IImage OutImage = null;

                ////图像转格式
                //MvGvspPixelType dstPixelType = MvGvspPixelType.PixelType_Gvsp_Mono8;

                //result = device.PixelTypeConverter.ConvertPixelType(frameOut.Image, out OutImage, dstPixelType);
                //if (result != MvError.MV_OK)
                //{
                //    MessageBox.Show("图像转换格式失败!");
                //    return null;
                //}

                bitmap = new Bitmap(frameOut.Image.ToBitmap());
                //bitmap = new Bitmap(OutImage.ToBitmap());
                device.StreamGrabber.FreeImageBuffer(frameOut);
                //OutImage.Dispose();
                frameOut.Dispose();
            }
            else
            {
                ShowErrorMsg("error", result);
                if (null != frameOut)
                    frameOut.Dispose();
                return null;
            }
           
            return bitmap;
        }
        private void bnGetParam_Click(object sender, EventArgs e)
        {

            //GetTriggerMode();

            IFloatValue floatValue;
            int result = device.Parameters.GetFloatValue("ExposureTime", out floatValue);
            if (result == MvError.MV_OK)
            {
                tbExposure = floatValue.CurValue;
            }

            result = device.Parameters.GetFloatValue("Gain", out floatValue);
            if (result == MvError.MV_OK)
            {
                tbGain = floatValue.CurValue;
            }

            result = device.Parameters.GetFloatValue("ResultingFrameRate", out floatValue);
            if (result == MvError.MV_OK)
            {
                tbFrameRate = floatValue.CurValue;
            }

            IEnumValue enumValue;
            result = device.Parameters.GetEnumValue("PixelFormat", out enumValue);
            if (result == MvError.MV_OK)
            {
                //foreach (var item in enumValue.SupportEnumEntries)
                //{
                //    cbPixelFormat.Items.Add(item.Symbolic);
                //    if (item.Symbolic == enumValue.CurEnumEntry.Symbolic)
                //    {
                //        cbPixelFormat.SelectedIndex = cbPixelFormat.Items.Count - 1;
                //    }
                //}

            }
        }

        private void ShowErrorMsg(string message, int errorCode)
        {
            string errorMsg;
            if (errorCode == 0)
            {
                errorMsg = message;
            }
            else
            {
                errorMsg = message + ": Error =" + String.Format("{0:X}", errorCode);
            }
            switch (errorCode)
            {
                case MvError.MV_E_HANDLE: errorMsg += " Error or invalid handle "; break;
                case MvError.MV_E_SUPPORT: errorMsg += " Not supported function "; break;
                case MvError.MV_E_BUFOVER: errorMsg += " Cache is full "; break;
                case MvError.MV_E_CALLORDER: errorMsg += " Function calling order error "; break;
                case MvError.MV_E_PARAMETER: errorMsg += " Incorrect parameter "; break;
                case MvError.MV_E_RESOURCE: errorMsg += " Applying resource failed "; break;
                case MvError.MV_E_NODATA: errorMsg += " No data "; break;
                case MvError.MV_E_PRECONDITION: errorMsg += " Precondition error, or running environment changed "; break;
                case MvError.MV_E_VERSION: errorMsg += " Version mismatches "; break;
                case MvError.MV_E_NOENOUGH_BUF: errorMsg += " Insufficient memory "; break;
                case MvError.MV_E_UNKNOW: errorMsg += " Unknown error "; break;
                case MvError.MV_E_GC_GENERIC: errorMsg += " General error "; break;
                case MvError.MV_E_GC_ACCESS: errorMsg += " Node accessing condition error "; break;
                case MvError.MV_E_ACCESS_DENIED: errorMsg += " No permission "; break;
                case MvError.MV_E_BUSY: errorMsg += " Device is busy, or network disconnected "; break;
                case MvError.MV_E_NETER: errorMsg += " Network error "; break;
            }

            //  MessageBox.Show(errorMsg, "PROMPT");
        }

        public void Disposable()
        {
            SDKSystem.Finalize();
            device.Close();

        }
        public void SetCameraParam(float gain, float exposure)
        {
            try
            {
                int result = 0;
                //相机增益

                device.Parameters.SetEnumValue("Exposure", 0);
                result = device.Parameters.SetFloatValue("ExposureTime", exposure);
                if (result != MvError.MV_ALG_OK)
                {
                    ShowErrorMsg("报关时间设置失败", result);
                }

                device.Parameters.SetEnumValue("GainAuto", 0);
                result = device.Parameters.SetFloatValue("Gain", gain);
                if (result != MvError.MV_ALG_OK)
                {

                }
            }
            catch (Exception ex)
            {

            }
        }


    }
}
