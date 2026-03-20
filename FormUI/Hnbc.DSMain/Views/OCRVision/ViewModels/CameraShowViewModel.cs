using Hnbc.DSMain.Common;
using Hnbc.DSMain.Views.HKvision;
using Hnbc.Tools.Logs;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Hnbc.DSMain.Views.OCRVision.ViewModels
{
    public class CameraShowViewModel : INotifyPropertyChanged
    {

        HKCameraSDK camera;
        public event PropertyChangedEventHandler PropertyChanged;
        //当前显示模式
        private bool _isShowingProcessedImage = false;
        // 切换按钮文本
        public string SwitchButtonText => _isShowingProcessedImage ? "处理后" : "处理前";

        // 新增命令：切换显示模式
        public DelegateCommand SwitchImageCommand { get; set; }

        // 文件监控器
        private FileSystemWatcher _fileWatcher;

        // 保存最后一张相机图片（用于切换回"处理前"时显示）
        private Bitmap _lastCameraImage;

        public bool IsSaveOKImage { get; set; } = ConfigUtil.Instance.IsSaveOKImage;
        public bool IsSaveNGImage { get; set; } = ConfigUtil.Instance.IsSaveNGImage;

        private ImageSource _ImageSource;
        public ImageSource ImageSource
        {
            get { return _ImageSource; }
            set
            {
                _ImageSource = value;
                OnPropertyChanged(nameof(this.ImageSource));
            }
        }

        private string _getImageTime;
        public string GetImageTime
        {
            get { return _getImageTime; }
            set
            {
                _getImageTime = value;
                OnPropertyChanged(nameof(this.GetImageTime));
            }
        }

        private string _getRunTime;
        public string GetRunTime
        {
            get { return _getRunTime; }
            set
            {
                _getRunTime = value;
                OnPropertyChanged(nameof(this.GetRunTime));
            }
        }

        public int GainValue { get; set; } = ConfigUtil.Instance.GainValue;
        public int ExposureValue { get; set; } = ConfigUtil.Instance.ExposureTime;
        /// <summary>
        /// 相机是否打开 已打开=true，否则为false
        /// </summary>
        public bool IsOpenMachine;
        public DelegateCommand ReadImageCommand { get; set; }

        public CameraShowViewModel()
        {
            ReadImageCommand = new DelegateCommand(ReadImage);
            SwitchImageCommand = new DelegateCommand(SwitchImage);

            CameraTriggetGanage.Instance.ImageUpdateEvent -= Instance_ImageUpdateEvent;
            CameraTriggetGanage.Instance.ImageUpdateEvent += Instance_ImageUpdateEvent;
            // 初始化文件监控
            InitializeFileWatcher();

            this.ImageSource = null;
        }

        private void Instance_ImageUpdateEvent(object sender, string e)
        {
            ServerLog.Instance.MainLog.Info("UI获取到图像");
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            var image = sender as Bitmap;
            // 保存最新的相机图片
            if (image != null)
            {
                // 释放旧的图片资源
                if (_lastCameraImage != null)
                {
                    _lastCameraImage.Dispose();
                }

                // 创建新的Bitmap副本
                _lastCameraImage = new Bitmap(image);
            }

            // 只有在"处理前"模式下，才更新显示
            if (!_isShowingProcessedImage)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    this.ImageSource = _lastCameraImage != null ? ConvertBitmapToImageSource(_lastCameraImage) : null;
                });
            }
            var item = e.Split(',');
            GetImageTime = item[0];
            GetRunTime = item[1];
            int saveDays = ConfigUtil.Instance.SaveDays;
            string imageName = $"{item[3]}_{DateTime.Now.ToString("yy-MM-dd-HH-mm-ss-FFF")}.jpg";
            if (item[2] == "0" && IsSaveNGImage)
            {
                SaveAsJpeg(image, $"Image\\NG\\{DateTime.Now.ToString("yyyy-MM-dd")}\\{imageName}", 100);
                CleanFoldersByCreationTime(basePath + "Image\\NG", saveDays, false);
                ServerLog.Instance.MainLog.Info($"图像识别 NG，采图时间{GetImageTime}毫秒，识别时间{GetRunTime}毫秒，图像名{imageName}");
            }
            if (item[2] == "1" && IsSaveOKImage)
            {
                SaveAsJpeg(image, $"Image\\OK\\{DateTime.Now.ToString("yyyy-MM-dd")}\\{imageName}", 100);
                CleanFoldersByCreationTime(basePath + "Image\\OK", saveDays, false);
                ServerLog.Instance.MainLog.Info($"图像识别 OK，采图时间{GetImageTime}毫秒，识别时间{GetRunTime}毫秒，图像名{imageName}");
            }

        }
        private void ReadImage()
        {

            CameraTriggetGanage.Instance.Gain = Convert.ToInt16(GainValue);
            CameraTriggetGanage.Instance.Exposure = Convert.ToInt16(ExposureValue);
            CameraTriggetGanage.Instance.OpenLight();
            System.Threading.Thread.Sleep(100);
            var image = CameraTriggetGanage.Instance.ReadImage();
            //this.ImageSource = ConvertBitmapToImageSource(image);
            // 保存图片到_lastCameraImage
            if (image != null)
            {
                // 释放旧的图片资源
                if (_lastCameraImage != null)
                {
                    _lastCameraImage.Dispose();
                }

                // 创建新的Bitmap副本
                _lastCameraImage = new Bitmap(image);
            }

            // 只有在"处理前"模式下才显示图片
            if (!_isShowingProcessedImage)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    this.ImageSource = _lastCameraImage != null ? ConvertBitmapToImageSource(_lastCameraImage) : null;
                });
            }
            //if (image == null)
            //return;
            //  CameraTriggetGanage.Instance.RunOCRDetect("H20023817", "", image);

        }

        public Bitmap ResizeImage(Bitmap originalImage)
        {
            double bl = double.Parse((originalImage.Width / originalImage.Height).ToString());
            double w = SystemParameters.WorkArea.Width * 0.25;
            double h = w / bl;

            int originalWidth = originalImage.Width;
            int originalHeight = originalImage.Height;
            float ratioX = (float)w / originalWidth;
            float ratioY = (float)h / originalHeight;
            float ratio = Math.Min(ratioX, ratioY);

            int newWidth = (int)(originalWidth * ratio);
            int newHeight = (int)(originalHeight * ratio);

            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics graphics = Graphics.FromImage(newImage))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }
        public ImageSource ConvertBitmapToImageSource(Bitmap bitmap)
        {
            bitmap = ResizeImage(bitmap);
            using (MemoryStream memory = new MemoryStream())
            {
                // 将Bitmap保存为PNG格式到内存流
                bitmap.Save(memory, ImageFormat.Png);
                memory.Position = 0; // 重置流位置
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad; // 立即加载数据
                bitmapImage.EndInit();
                bitmapImage.Freeze(); // 可选：跨线程使用时冻结对象

                return bitmapImage;
            }
        }

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }


        public void SaveAsJpeg(Bitmap bitmap, string path, long quality)
        {

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(basePath, path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            ImageCodecInfo jpegEncoder = GetEncoder(ImageFormat.Jpeg);
            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);
            // 保存图片
            bitmap.Save(fullPath, jpegEncoder, encoderParams);
            bitmap.Dispose();

        }

        public ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                    return codec;
            }
            return null;
        }


        /// <summary>
        /// 根据文件夹创建时间执行清理
        /// </summary>
        /// <param name="rootPath">监控根目录</param>
        /// <param name="maxAgeDays">最大保留天数</param>
        /// <param name="dryRun">试运行模式(不实际删除)</param>
        private void CleanFoldersByCreationTime(string rootPath, int maxAgeDays, bool dryRun)
        {
            if (!Directory.Exists(rootPath))
            {
                Console.WriteLine($"监控目录不存在: {rootPath}");
                return;
            }

            if (maxAgeDays < 1)
            {
                throw new ArgumentException("保留天数不能小于1天");
            }

            // 系统目录保护 ----------------------------------------------------
            // 定义禁止操作的系统关键目录(包括子目录)
            var protectedPaths = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };

            // 遍历目标目录下的所有子文件夹 -------------------------------------
            foreach (string folderPath in Directory.EnumerateDirectories(rootPath))
            {
                try
                {
                    // 跳过系统关键目录 -----------------------------------------
                    bool isProtected = false;
                    foreach (var protectedPath in protectedPaths)
                    {
                        if (folderPath.StartsWith(protectedPath, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"⚠️ 跳过系统目录: {folderPath}");
                            isProtected = true;
                            break;
                        }
                    }
                    if (isProtected) continue;

                    // 获取文件夹信息 -------------------------------------------
                    var dirInfo = new DirectoryInfo(folderPath);

                    // 使用UTC时间避免时区问题 ----------------------------------
                    DateTime createTimeUtc = dirInfo.CreationTimeUtc;
                    DateTime cutoffTimeUtc = DateTime.UtcNow.AddDays(-maxAgeDays);

                    // 显示检查信息 ---------------------------------------------
                    Console.WriteLine($"\n检查目录: {dirInfo.Name}");
                    Console.WriteLine($"完整路径: {dirInfo.FullName}");
                    Console.WriteLine($"创建时间: {createTimeUtc.ToLocalTime():yyyy-MM-dd HH:mm}");
                    Console.WriteLine($"过期时间: {cutoffTimeUtc.ToLocalTime():yyyy-MM-dd HH:mm}");

                    // 时间判断逻辑 ---------------------------------------------
                    if (createTimeUtc < cutoffTimeUtc)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($" 标记为待删除 (已存在 {(DateTime.UtcNow - createTimeUtc).TotalDays:N1} 天)");
                        Console.ResetColor();

                        // 实际删除操作 ---------------------------------------
                        if (!dryRun)
                        {
                            DeleteDirectoryWithRetry(dirInfo);
                        }
                    }
                    else
                    {
                        Console.WriteLine(" 未过期，保留目录");
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"处理目录失败: {ex.Message}");
                    Console.ResetColor();
                }
            }
        }
        /// <summary>
        /// 安全删除目录(带重试机制)
        /// </summary>
        /// <param name="directory">目录信息对象</param>
        private void DeleteDirectoryWithRetry(DirectoryInfo directory)
        {
            const int MAX_RETRY = 3;       // 最大重试次数
            const int RETRY_DELAY = 2000;  // 重试间隔(毫秒)

            // 第一阶段：删除所有子内容 -----------------------------------------
            try
            {
                Console.WriteLine("正在清理子项...");

                // 删除所有文件(包括只读文件)
                foreach (FileInfo file in directory.GetFiles("*", SearchOption.AllDirectories))
                {
                    try
                    {
                        if (file.IsReadOnly)
                        {
                            file.IsReadOnly = false; // 解除只读属性
                        }
                        file.Delete();
                        Console.WriteLine($"已删除文件: {file.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"删除文件失败 [{file.Name}]: {ex.Message}");
                    }
                }

                // 删除所有子目录
                foreach (DirectoryInfo subDir in directory.GetDirectories("*", SearchOption.AllDirectories))
                {
                    try
                    {
                        subDir.Delete(true);
                        Console.WriteLine($"已删除子目录: {subDir.Name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"删除子目录失败 [{subDir.Name}]: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清理子项时发生错误: {ex.Message}");
            }

            // 第二阶段：重试删除主目录 -----------------------------------------
            for (int i = 1; i <= MAX_RETRY; i++)
            {
                try
                {
                    directory.Refresh();
                    if (!directory.Exists)
                    {
                        Console.WriteLine("目录已不存在");
                        return;
                    }

                    Console.WriteLine($"尝试删除目录(第 {i} 次)...");
                    directory.Delete(true);
                    break;
                }
                catch (IOException ex)  // 文件被占用等错误
                {
                    Console.WriteLine($"删除失败: {ex.Message}");
                    if (i < MAX_RETRY)
                    {
                        Console.WriteLine($"{RETRY_DELAY}ms后重试...");
                        System.Threading.Thread.Sleep(RETRY_DELAY);
                    }
                }
                catch (UnauthorizedAccessException ex)  // 权限问题
                {
                    Console.WriteLine($"权限不足: {ex.Message}");
                    break;
                }
            }
        }

        public bool IsShowingProcessedImage
        {
            get { return _isShowingProcessedImage; }
            set
            {
                _isShowingProcessedImage = value;
                OnPropertyChanged(nameof(IsShowingProcessedImage));
                OnPropertyChanged(nameof(SwitchButtonText));

                // 切换显示模式时，更新显示
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (_isShowingProcessedImage)
                    {
                        // 显示处理后图片
                        LoadProcessedImage();
                    }
                    else
                    {
                        // 显示最后一张处理前图片（相机图片）
                        // 如果_lastCameraImage为null，则设置ImageSource为null显示空白
                        if (_lastCameraImage != null)
                        {
                            this.ImageSource = ConvertBitmapToImageSource(_lastCameraImage);
                        }
                        else
                        {
                            this.ImageSource = null; // 设置null显示空白
                        }
                    }
                });
            }
        }

        private void InitializeFileWatcher()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "processed_image.jpg");
            string directory = Path.GetDirectoryName(filePath);
            string fileName = Path.GetFileName(filePath);

            if (Directory.Exists(directory))
            {
                _fileWatcher = new FileSystemWatcher(directory, fileName)
                {
                    NotifyFilter = NotifyFilters.LastWrite
                };

                _fileWatcher.Changed += OnProcessedImageChanged;
                _fileWatcher.EnableRaisingEvents = true;
            }
        }

        private void OnProcessedImageChanged(object sender, FileSystemEventArgs e)
        {
            // 延迟处理，确保文件写入完成
            //Thread.Sleep(100);

            // 在UI线程执行
            Application.Current.Dispatcher.Invoke(() =>
            {
                // 只有在显示处理后图片时才刷新
                if (_isShowingProcessedImage)
                {
                    LoadProcessedImage();
                }
            });
        }

        private void SwitchImage()
        {
            IsShowingProcessedImage = !IsShowingProcessedImage;
        }

        private void LoadProcessedImage()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "processed_image.jpg");

            if (File.Exists(filePath))
            {
                try
                {
                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var bitmap = new Bitmap(fileStream))
                    {
                        this.ImageSource = ConvertBitmapToImageSource(bitmap);
                    }
                }
                catch (Exception ex)
                {
                    ServerLog.Instance.MainLog.Error($"加载处理后图片失败: {ex.Message}");
                    // 如果加载失败，设置null显示空白
                    this.ImageSource = null;
                }
            }
            else
            {
                ServerLog.Instance.MainLog.Error($"处理后图片不存在: {filePath}");
                // 如果文件不存在，设置null显示空白
                this.ImageSource = null;
            }
        }



        //public bool RunOCRDetect(string targetText1, string targetText2, Bitmap image = null)
        //{
        //    bool res = false;
        //    Stopwatch stopwatch = new Stopwatch();
        //    if (image == null)
        //    {
        //        var im = CameraTriggetGanage.Instance.ReadImage();
        //        res = CameraTriggetGanage.Instance.RunOCRDetect(targetText1, targetText2, im);
        //    }
        //    else
        //    {
        //        res = CameraTriggetGanage.Instance.RunOCRDetect(targetText1, targetText2, image);
        //    }
        //    stopwatch.Stop();
        //    GetRunTime = stopwatch.ElapsedMilliseconds.ToString();
        //    return res;

        //}

    }
}
