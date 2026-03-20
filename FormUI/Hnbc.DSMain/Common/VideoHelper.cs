using AForge.Video;
using AForge.Video.DirectShow;
using AForge.Video.FFMPEG;
using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Net;
using System.Threading;
using System.Runtime.InteropServices;

namespace Hnbc.DSMain
{
    public class VideoHelper
    {  //变量声明
        private VideoFileWriter videoFileWriter = null;
        private VideoCaptureDevice videoCaptureDevice = null;
        //计时器
        private System.Diagnostics.Stopwatch stopwatch = null;

        private MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        //private HcgVideo hcgVideo;

        private string FieldName { set; get; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public VideoHelper()
        {
        }

        /// <summary>
        /// 录像事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="eventArgs"></param>
        private void video_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap bitmap = eventArgs.Frame;
                videoFileWriter.WriteVideoFrame(bitmap, stopwatch.Elapsed);

            }
            catch (Exception ex)
            {
                //记录日志
            }

        }

        ///// <summary>
        ///// 开始录像
        ///// </summary>
        //public void Start()
        //{
        //    try
        //    {

        //        FilterInfoCollection filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        //        if (filterInfoCollection.Count > 0)
        //        {
        //            //文件流
        //            videoFileWriter = new VideoFileWriter();

        //            videoCaptureDevice = new VideoCaptureDevice(filterInfoCollection[0].MonikerString);
        //            videoCaptureDevice.DesiredFrameSize = new System.Drawing.Size(640, 480);
        //            videoCaptureDevice.DesiredFrameRate = 60;
        //            videoCaptureDevice.NewFrame += new NewFrameEventHandler(video_NewFrame);
        //            videoCaptureDevice.Start();

        //            DateTime time = DateTime.Now;
        //            FieldName = string.Format(@"{0}{1}\{2}\{3}\{4}\{5}.wmv", ConfigUtil.Instance.LaoctionVideoUrl, "HcVideo",
        //                time.Year.ToString(""), time.Month.ToString(""), time.Day.ToString(""),
        //                time.ToString("yyyyMMddHHmmss"));
        //            //创建文件夹
        //            FileInfo fInfo = new FileInfo(FieldName);
        //            if (!Directory.Exists(fInfo.DirectoryName))
        //            {
        //                Directory.CreateDirectory(fInfo.DirectoryName);
        //            }
        //            // 创建新视屏
        //            videoFileWriter.Open(FieldName, 640, 480, 60, VideoCodec.WMV2);
        //            //开始计时 ，主要用于结束的时间
        //            stopwatch = System.Diagnostics.Stopwatch.StartNew();

        //            //存储数据库记录，Insert记录，共工作站查询记录
        //            //....
        //            MSysVideo sysVideo = new MSysVideo();
        //            sysVideo.VideoId = time.ToString("yyyyMMddHHmmss");
        //            sysVideo.MachineId = OwnerUser.Instance.CurrentMachine.MachineID;
        //            sysVideo.UserId = OwnerUser.Instance.CurrentLoginUser.UserID;
        //            sysVideo.StartTime = time;
        //            sysVideo.EndTime = time;
        //            // sysVideo.VideoUrl = string.Format("{0}.wmv", time.ToString("yyyyMMddHHmmss"));
        //            sysFramBusiness.AddSysVideo(sysVideo);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //日志
        //    }
        //}

        /// <summary>
        /// 停止录像
        /// </summary>
        public void Stop()
        {
            //说明录像没启动
            if (videoCaptureDevice == null)
            {
                return;
            }
            //第一步：修改Update 数据库的结束时间End 和标记位置，视频已经录结束

            //第二步：停止视屏
            videoCaptureDevice.SignalToStop();
            videoCaptureDevice.WaitForStop();
            //第三步：关闭视频流
            videoFileWriter.Close();

            //第四步：判断和删除三个月前的视频 
            //1、查询数据三个月以前的数据，通过StartTime 
            //2、删除数据库记录
            //3、删除本地视频
            //if (System.IO.File.Exists(item.VideoURL))
            //{
            //    File.Delete(item.VideoURL);
            //}
        }


 
        public AutoResetEvent AutoReset = new AutoResetEvent(false);
 





        public Queue<string> QueueVideoUrl = new Queue<string>();

        ///// <summary>
        ///// 每一个小时获取一次
        ///// </summary>
        ///// <returns></returns>
        //public void LoadVideoUrlPath()
        //{
        //    //上传昨天的数据
        //    DateTime time = DateTime.Now.AddDays(-1);
        //    string path = string.Format(@"{0}{1}\{2}\{3}\{4}\", ConfigUtil.Instance.LaoctionVideoUrl, "HcVideo", time.Year.ToString(), time.Month.ToString(), time.Day.ToString());


        //    if (Directory.Exists(path))//判断是否存在
        //    {
        //        DirectoryInfo folder = new DirectoryInfo(path);
        //        FileInfo[] files = folder.GetFiles();
        //        foreach (FileInfo file in folder.GetFiles())
        //        {
        //            //添加到集合
        //            QueueVideoUrl.Enqueue(file.FullName);
        //        }
        //    }
        //}



        ///// <summary>
        ///// FTP上传函数
        ///// </summary>
        //public void UploadFileAsync()
        //{
        //    if (SysMemory.Instance.SysConfigDictioary.ContainsKey(SysConfigKey.FtpVideoUpload))
        //    {
        //        string ftpServerIP = SysMemory.Instance.SysConfigDictioary[SysConfigKey.FtpVideoUpload];
        //        if (!String.IsNullOrEmpty(ftpServerIP))
        //        {
        //            while (true)
        //            {
        //                AutoReset.WaitOne();

        //                string path = QueueVideoUrl.Count > 0 ? QueueVideoUrl.Dequeue() : null;
        //                if (path != null)
        //                {
        //                    try
        //                    {
        //                        string fieldName = Path.GetFileNameWithoutExtension(path);
        //                        DateTime time = DateTime.ParseExact(fieldName, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);

        //                        if (!sysFramBusiness.ExistsSysVideo(fieldName, OwnerUser.Instance.CurrentMachine.MachineID, string.Format("{0}.wmv", fieldName)))
        //                        {
        //                            //  string path = @"F:\调试工具\tcp-assist.rar";
        //                            bool isupdateState = FtpUploadFile(ftpServerIP, path);

        //                            if (isupdateState)
        //                            {
        //                                MSysVideo sysVideo = new MSysVideo();
        //                                sysVideo.VideoId = fieldName;
        //                                sysVideo.MachineId = OwnerUser.Instance.CurrentMachine.MachineID;
        //                                sysVideo.VideoUrl = string.Format("{0}.wmv", fieldName);
        //                                sysFramBusiness.UpdateSysVideo(sysVideo);
        //                                //上传完成
        //                                AutoReset.Set();
        //                            }
        //                            else
        //                            {
        //                                //如果异常则需要将本条信息添加到最后，等会儿继续上传。 
        //                                QueueVideoUrl.Enqueue(path);
        //                                Thread.Sleep(3600 * 1000);
        //                                //上传完成
        //                                AutoReset.Set();

        //                            }
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        //如果异常，则需要将本条信息添加到最后，等会儿继续上传。
        //                        QueueVideoUrl.Enqueue(path);
        //                        Thread.Sleep(3600 * 1000);
        //                        //如果集合中没有值，
        //                        AutoReset.Set();
        //                    }
        //                }
        //                else
        //                {
        //                    //如果集合中没有值，
        //                    AutoReset.Set();
        //                    //等待24小时，一天时间，在上传
        //                    Thread.Sleep(8600 * 1000);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            OwnerLog.Instance.MainLog.Info("sysVedioUpload 地址为空无法上传视频数据 。");
        //        }
        //    }

        //}





        ///// <summary>
        ///// FTP 上传时间
        ///// </summary>
        ///// <param name="ftpserverIp"></param>
        ///// <param name="fieldName"></param>
        ///// <returns></returns>
        //public bool FtpUploadFile(string ftpserverIp, string fieldName)
        //{
        //    try
        //    {
        //        FileInfo fileInf = new FileInfo(fieldName);
        //        string uri =   ftpserverIp + "/" + fileInf.Name;
        //        FtpWebRequest reqFTP = reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri( ftpserverIp + "/" + fileInf.Name));

        //        //string uri = "ftp://" + ftpserverIp + "/" + fileInf.Name;
        //        //FtpWebRequest reqFTP = reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + ftpserverIp + "/" + fileInf.Name));

        //        reqFTP.Credentials = new NetworkCredential();

        //        reqFTP.KeepAlive = false;
        //        reqFTP.Method = WebRequestMethods.Ftp.UploadFile;
        //        reqFTP.UseBinary = true;
        //        reqFTP.ContentLength = fileInf.Length;

        //        int buffLength = 1024;
        //        byte[] buff = new byte[buffLength];
        //        int contentLen;
        //        FileStream fs = fileInf.OpenRead();

        //        Stream strm = reqFTP.GetRequestStream();
        //        contentLen = fs.Read(buff, 0, buffLength);
        //        while (contentLen != 0)
        //        {
        //            strm.Write(buff, 0, contentLen);
        //            contentLen = fs.Read(buff, 0, buffLength);
        //        }
        //        strm.Close();
        //        fs.Close();

        //        //上传成功
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message, "Upload Error");
        //    }

        //    return false;
        //}




    }
}
