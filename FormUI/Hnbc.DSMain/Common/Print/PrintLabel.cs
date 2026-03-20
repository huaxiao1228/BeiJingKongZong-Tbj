using Hnbc.DSMain.Common;
using Hnbc.DSMain.Common.Print;
using Hnbc.DSMain.PrintTemplate.Helpers;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Logs;
using Microsoft.Expression.Markup.OpenAjax;
using NPOI.HSSF.Record.Formula.Functions;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
namespace Hnbc.DSMain.Print
{
    public class PrintLabel
    {
        // 当前需要贴标的处方详情信息

        private DsPrescriptionDetail _currentDsPrescriptionDetaile = new DsPrescriptionDetail();
        PrintCommon printCommon;
        //分别放大的倍数
        int multipleY;
        int multipleX;
        int fontMultiple;
        //构造函数无需返回值修饰符
        public PrintLabel(DsPrescriptionDetail detail)
        {
            multipleX = ConfigUtil.Instance.PrintTemplateX;
            multipleY = ConfigUtil.Instance.PrintTemplateY;
            fontMultiple = ConfigUtil.Instance.PrintTemplateSize;
            _currentDsPrescriptionDetaile = detail;
            printCommon = new PrintCommon(_currentDsPrescriptionDetaile);
        }

        public void Print()
        {

            if (!File.Exists(Config.Instance.PrintFilePath))
            {
                ServerLog.Instance.MainLog.Info(string.Format("少模板啦~~~，模板路径应该为：{0}", Config.Instance.PrintFilePath));
                return;
            }
            List<DrawItem> items = DrawHelper.GetDrawItem(Config.Instance.PrintFilePath);
            // 从模板中读取缩放比例
            foreach (DrawItem item in items)
            {
                if (item is DrawPage)
                {
                    DrawPage page = item as DrawPage;
                    float printScale = page.PrintScale;

                    // 读取到缩放值，更新 multipleY/multipleX/fontMultiple 这3个值 这个只适合标准打印机，贴标机的打印机不是标准打印机不适用
                    /*multipleX = (int)(ConfigUtil.Instance.PrintTemplateX * printScale);
                    multipleY = (int)(ConfigUtil.Instance.PrintTemplateY * printScale);
                    fontMultiple = (int)(ConfigUtil.Instance.PrintTemplateSize * printScale);*/

                    ServerLog.Instance.MainLog.Info($"加载模板缩放比例: {printScale}, 更新后的倍数: X={multipleX}, Y={multipleY}, Font={fontMultiple}");
                    break;
                }
            }

            // 将更新后的倍数传递给 PrintCommon
            if (printCommon != null)
            {
                printCommon.UpdateMultiples(multipleX, multipleY, fontMultiple);
            }
            ServerLog.Instance.MainLog.Info(string.Format("开始打开打印机：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
            if (TSCLib.openport(ConfigUtil.Instance.PrintName) == 1)
            {
                ServerLog.Instance.MainLog.Info(string.Format("结束打开打印机：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                ServerLog.Instance.MainLog.Info(string.Format("开始发送清零指令：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                TSCLib.clearbuffer();
                ServerLog.Instance.MainLog.Info(string.Format("结束发送清零指令：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                //printCommon = new PrintCommon(_currentDsPrescriptionDetaile);
                printCommon.SetDsPrescriptionDetail(_currentDsPrescriptionDetaile);
                PrintContent(items);
                ServerLog.Instance.MainLog.Info(string.Format("结束发送打印内容：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                ServerLog.Instance.MainLog.Info(string.Format("开始打印：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                TSCLib.printlabel("1", "1"); //打印一份，一张
                ServerLog.Instance.MainLog.Info(string.Format("结束打印：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                TSCLib.Instance.ClosePort(); //打印机关闭
            }
            else
            {
                ServerLog.Instance.MainLog.Error("打印机打开错误。");
            }
        }

        public void Print1()
        {

            if (!File.Exists(Config.Instance.PrintFilePath))
            {
                ServerLog.Instance.MainLog.Info(string.Format("少模板啦~~~，模板路径应该为：{0}", Config.Instance.PrintFilePath));
                return;
            }
            List<DrawItem> items = DrawHelper.GetDrawItem(Config.Instance.PrintFilePath);
            ServerLog.Instance.MainLog.Info(string.Format("开始打开打印机：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
            if (TSCLib.openport(ConfigUtil.Instance.PrintName) == 1)
            {
                ServerLog.Instance.MainLog.Info(string.Format("结束打开打印机：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                ServerLog.Instance.MainLog.Info(string.Format("开始发送清零指令：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                TSCLib.clearbuffer();
                ServerLog.Instance.MainLog.Info(string.Format("结束发送清零指令：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                printCommon = new PrintCommon(_currentDsPrescriptionDetaile);
                PrintContent(items);
                ServerLog.Instance.MainLog.Info(string.Format("结束发送打印内容：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                ServerLog.Instance.MainLog.Info(string.Format("开始打印：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                ServerLog.Instance.MainLog.Info(string.Format("结束打印：{0}", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                TSCLib.Instance.ClosePort(); //打印机关闭
            }
            else
            {
                ServerLog.Instance.MainLog.Error("打印机打开错误。");
            }
        }
        void PrintContent(List<DrawItem> items)
        {
            foreach (DrawItem item in items)
            {
                if (item is DrawText)
                {
                    printCommon.PrintText(item);
                }
                else if (item is DrawLabel)
                {
                    PrintLabelInfo(item);
                }
                else if (item is DrawBarCode)
                {
                    printCommon.PrintQRCode(item);
                }
                else if (item is DrawLine)
                {
                    printCommon.PrintStraightLine(item);
                }
            }
        }
        //打印内容
        void PrintLabelInfo(DrawItem item)
        {
            switch (Config.Instance.HospitalType)
            {
                case HospitalType.Default:
                case HospitalType.XuChang:
                case HospitalType.KunMinErtong:
                case HospitalType.ShunDe:
                case HospitalType.ZhuMaDian:
                case HospitalType.ZhangZhouSY:
                case HospitalType.SheYang:
                case HospitalType.ZheJiangZL:
                    PrintDefaultLable(item);
                    break;
                default:
                    break;
            }
        }
        /// <summary>
        /// 打印图片
        /// </summary>
        /// <param name="p"></param>
        //private void PrintPCX(Point p, string name)
        //{
        //    //先下载图片
        //    ////downloadpcx("D:\pic.pcx","PIC")
        //    string path = AppDomain.CurrentDomain.BaseDirectory + name + ".BMP";

        //    if (File.Exists(path))
        //    {

        //        #region PCX
        //        //下载图片
        //        int download = TSCLib.downloadpcx(path, name + ".BMP");

        //        #endregion
        //        #region BMP
        //        if (download == 1)
        //        {
        //            //BMP格式图片没有下载函数，只能通过DiagTool工具下载到打印机，再通过以下函数调用打印
        //            //仅支持 1-bit (单色图) 和 8-bit (256 色) BMP 图片

        //            string bmpstr = "PUTBMP " + (p.X * multipleX) + "," + (p.Y * multipleY) + ",\"" + name + ".BMP\"";
        //            TSCLib.Instance.Sendcommand(bmpstr);
        //        }
        //        #endregion
        //    }
        //}
        //默认打印
        void PrintDefaultLable(DrawItem item)
        {
            DrawLabel di = item as DrawLabel;
            //打印标题
            if (string.Compare(di.Id, "Label", true) == 0)
            {
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, di.Text);
            }
            //处理子数据(药品名称，规格，剂量，数量)
            else if (string.Compare(di.Id, "DrugName", true) == 0 || string.Compare(di.Id, "DrugSpec", true) == 0 || string.Compare(di.Id, "Dosage", true) == 0 || string.Compare(di.Id, "Quality", true) == 0 || string.Compare(di.Id, "ExtendDetail1", true) == 0 || string.Compare(di.Id, "ProducerName", true) == 0)
            {
                PrintPreDetailInfo(di);
            }

            //else if (string.Compare(di.Id, "Doctor", true) == 0 || string.Compare(di.Id, "Pharmacist", true) == 0 || string.Compare(di.Id, "pyr", true) == 0 || string.Compare(di.Id, "pyhdr", true) == 0 || string.Compare(di.Id, "cpr", true) == 0 || string.Compare(di.Id, "fhr", true) == 0)
            //{
            //    string str = GetValue(di.Id);
            //    if (!string.IsNullOrEmpty(str))
            //        PrintPCX(di.Location, str);
            //}
            else if (string.Compare(di.Id, "FinishTime", true) == 0)
            {
                //PrintPreDetailInfo(di);
                //string tempStr = DateTime.Parse(LabelDataConvert(di)).ToString("yyyy-MM-dd");
                //日期格式给的是正确的，无需处理
                string tempStr = GetValue(di.Id);

                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);

            }
            else if (string.Compare(di.Id, "IsHistory", true) == 0)
            {
                //PrintPreDetailInfo(di);
                //string tempStr = DateTime.Parse(LabelDataConvert(di)).ToString("yyyy-MM-dd");
                //日期格式给的是正确的，无需处理
                string tempStr = GetValue(di.Id);
                if(!string.IsNullOrEmpty(tempStr))
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, "B");

            }
            else if (string.Compare(di.Id, "PrintDateTime", true) == 0)
            {
                //PrintPreDetailInfo(di);
                // string tempStr = DateTime.Parse(LabelDataConvert(di)).ToString("yyyy-MM-dd");
                string tempStr = DateTime.Parse(LabelDataConvert(di)).ToString("yyyy-MM-dd HH:mm:ss");
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);

            }
            else if (string.Compare(di.Id, "MedicineTip", true) == 0)
            {
                //PrintPreDetailInfo(di);
                //string tempStr = DateTime.Parse(LabelDataConvert(di)).ToString("yyyy-MM-dd");
                string tempStr = LabelDataConvert(di);
                List<int> firstLength = CutStringByteNumList(tempStr, 7);
                int lenNum = firstLength.Count;
                if (lenNum == 0)
                {
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);
                }
                else if (lenNum >= 1)
                {
                    string Name1 = tempStr.Substring(0, firstLength[0]);
                    string Name2 = tempStr.Substring(firstLength[0], tempStr.Length - firstLength[0]);
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name1);
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY+40, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name2);
                }
            }
            else if (string.Compare(di.Id, "Extended5", true) == 0)//
            {
                string str = GetValue(di.Id);
                List<int> firstLength = CutStringByteNumList(str, 15);
                int lenNum = firstLength.Count;
                if (lenNum == 0)
                {
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + 20, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, str);
                }
                else
                {
                    string Name1 = str.Substring(0, firstLength[0]);
                    string Name2 = str.Substring(firstLength[0], str.Length - firstLength[0]);
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name1);
                    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + 40, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name2);
                }
            }
            else if (string.Compare(di.Id, "Extended4", true) == 0)
            {

                string str = GetValue(di.Id);
                string tempStr = "(" + str + ")";
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);


            }
            else if (string.Compare(di.Id, "ScheduleName", true) == 0)
            {

                string str = GetValue(di.Id);
                string tempStr = "【" + str + "】";
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);


            }
            else
            {
                string tempStr = LabelDataConvert(di);
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, tempStr);
            }
        }
        /// <summary>
        /// 打印图片
        /// </summary>
        /// <param name="p"></param>
        private void PrintPCX(System.Drawing.Point p, string name,int left,int h)
        {
            //先下载图片
            ////downloadpcx("D:\pic.pcx","PIC")
            string path = AppDomain.CurrentDomain.BaseDirectory + name + ".BMP";

            if (File.Exists(path))
            {

                #region PCX
                //下载图片
                int download = TSCLib.downloadpcx(path, name + ".BMP");

                #endregion
                #region BMP
                if (download == 1)
                {
                    //BMP格式图片没有下载函数，只能通过DiagTool工具下载到打印机，再通过以下函数调用打印
                    //仅支持 1-bit (单色图) 和 8-bit (256 色) BMP 图片

                    string bmpstr = "PUTBMP " + ((p.X * multipleX)+ left) + "," + ((p.Y * multipleY)+h) + ",\"" + name + ".BMP\"";
                    TSCLib.Instance.Sendcommand(bmpstr);
                }
                #endregion
            }
        }
        //处理处方信息
        private string LabelDataConvert(DrawLabel di)
        {
            string tempStr = string.Empty;
            if (string.Compare(di.Id, "Standingorder", true) == 0)
            {
                if (GetValue(di.Id) == "1")
                {
                    tempStr = "长期";
                }
                else
                {
                    tempStr = "临时";
                }
            }
            else if (string.Compare(di.Id, "FinishTime", true) == 0)
            {
                string tmp = GetValue(di.Id);
                //if (tmp.LastIndexOf(":00") > -1)
                //{
                //    tmp = tmp.Substring(0, tmp.Length - 8);
                //}
                tempStr = string.Format("{0}", tmp.Replace("/", "-"));
            }
            else if (string.Compare(di.Id, "FinishTimeHour", true) == 0)
            {
                //PropertyInfo Timeinfo = startLabelPrescription.GetType().GetProperties().FirstOrDefault(s => string.Compare(s.Name, "FinishTime", true) == 0);
                /*string tmp = GetValue("FinishTime");
                if (tmp.LastIndexOf(":00") > -1)
                {
                    tmp = Convert.ToDateTime(tmp).Hour.ToString();
                }
                tempStr = tmp;*/
                // 新逻辑：获取年月日 小时:分钟格式
                string tmp = GetValue("FinishTime");
                if (!string.IsNullOrEmpty(tmp))
                {
                    DateTime dt;
                    if (DateTime.TryParse(tmp, out dt))
                    {
                        // 格式化为 "yyyy-MM-dd HH:mm"
                        tempStr = dt.ToString("yyyy-MM-dd HH:mm");
                    }
                    else
                    {
                        tempStr = tmp; // 如果解析失败，返回原值
                    }
                }
                else
                {
                    tempStr = string.Empty;
                }
            }
            else if (string.Compare(di.Id, "CreateTime", true) == 0)
            {
                tempStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            }
            else if (string.Compare(di.Id, "Pharmacology", true) == 0)
            {
                tempStr = GetPharmacology(di.Id);
            }
            //else if (string.Compare(di.Id, "ReceiptID", true) == 0)
            //{
            //    tempStr = "住院号:" + GetValue(di.Id);
            //}
            else if (string.Compare(di.Id, "BedNo", true) == 0)
            {
                tempStr = string.Format("{0}", GetValue(di.Id)).Replace("室", "");
            }//
            else if (string.Compare(di.Id, "ScheduleId", true) == 0)
            {
                string scheculeName = GetValue(di.Id);
                tempStr = string.Format("{0} 批", scheculeName);
            }
            else if (string.Compare(di.Id, "DrugSpecies", true) == 0)
            {
                string DrugSpecies = GetValue(di.Id);
                if (DrugSpecies.Length > 8)
                {
                    tempStr ="("+ string.Format("{0}", DrugSpecies.Substring(0, 8))+")";
                }
                else
                {
                    tempStr = "(" + DrugSpecies + ")";
                }
            }
            else if (string.Compare(di.Id, "MedicineTip", true) == 0)
            {
                tempStr = string.Join("|", LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas.Where(p => p.PrescriptionID == _currentDsPrescriptionDetaile.PrescriptionID && p.ScheduleID == _currentDsPrescriptionDetaile.ScheduleID && !string.IsNullOrEmpty(p.MedicineTip)).Select(k => k.MedicineTip).ToArray());
            }
            else if (string.Compare(di.Id, "Remark", true) == 0)
            {
                string medicineTip = string.Join("|", LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas.Where(p => p.PrescriptionID == _currentDsPrescriptionDetaile.PrescriptionID && p.ScheduleID == _currentDsPrescriptionDetaile.ScheduleID && !string.IsNullOrEmpty(p.MedicineTip)).Select(k => k.MedicineTip).ToArray());
                tempStr = GetValue(di.Id) + medicineTip;
            }
            /*else if (string.Compare(di.Id, "DrugEjectorName", true) == 0)
            {//排药人显示当前登录人
                tempStr = OwnerUser.Instance.CurrentLoginUser.EmployeeName;
            }*/
            else
            {
                tempStr = GetValue(di.Id);
            }
            return tempStr;
        }
        //处理处方子信息
        private void PrintPreDetailInfo(DrawLabel di)
        {
            //获得溶媒子信息（防止搜索多个批次重复了）
            List<DsPrescriptionDetail> lsPrescriptionDetail = LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas.Where(p => p.PrescriptionID == _currentDsPrescriptionDetaile.PrescriptionID && p.ScheduleID == _currentDsPrescriptionDetaile.ScheduleID).OrderBy(p => p.IsMenstruum).ToList();//先出溶媒，再出主药，打印的时候进行排序
            int count = 0;
            foreach (DsPrescriptionDetail detail in lsPrescriptionDetail)
            {
                int countWidth = 70;//每行高度
                switch (di.Id)
                {
                    case "DrugName":
                        PrintDrugName(di, detail, count, countWidth);
                        break;
                    case "DrugSpec":
                        PrintDrugSpec(di, detail, count, countWidth);
                        break;
                    case "Dosage":
                        //case "UseQty":
                        PrintDosage(di, detail, count, countWidth);
                        break;
                    case "Quality":
                        //case "UseQty":
                        PrintQuality(di, detail, count, countWidth);
                        break;
                   case "ExtendDetail1":
                        //case "UseQty":
                        PrintExtendDetail1(di, detail, count, countWidth);
                        break;
                    case "ProducerName":
                        //case "UseQty":
                        PrintProducerName(di, detail, count, countWidth);
                        break;
                    default:
                        PrintDefault(di, detail, count, countWidth);
                        break;
                }
                //只有这两项可能换行,有一项需要换行，那相应的其它都要空出位置
                string strDrugName = GetValue("DrugName", detail);
                string strDosage = GetValue("Dosage", detail).Trim();
                //string strDrugSpec_s = GetValue("DrugSpec_s", detail);
                //计算需要换多少行
                //int NameCount = CutStringByteNumList(strDrugName, 15).Count;
                int NameCount = CutStringByteNumList(strDrugName, 17).Count;
                int DosageCount = CutStringByteNumList(strDosage, 4.5).Count;
                //int Spec_sCount = CutStringByteNumList(strDrugSpec_s, 5).Count;

                //有多行也只换一行，超过了就不管了
                if (NameCount > 1) NameCount = 1;
                if (DosageCount > 1) DosageCount = 1;
                //if (Spec_sCount > 1) Spec_sCount = 1;

                //如果有一个换行，其它也要空出位置
                //if (NameCount > 0)
                if (NameCount > 0 || DosageCount > 0)
                {
                    //count += NameCount + 1;
                    count += NameCount > DosageCount ? NameCount + 1 : DosageCount + 1;
                }
                else
                {
                    count++;
                }
            }
        }

        #region  处理的方法
        //获取属性的值
        // 获取属性的值
        public string GetValue(string propertyName)
        {
            string value = "";

            // 处理 _rotate 后缀
            string actualPropertyName = propertyName;
            if (actualPropertyName.EndsWith("_rotate"))
            {
                actualPropertyName = actualPropertyName.Substring(0, actualPropertyName.Length - "_rotate".Length);
            }

            try
            {
                value = _currentDsPrescriptionDetaile.GetType().GetProperty(actualPropertyName).GetValue(_currentDsPrescriptionDetaile, null).ToString();
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}\r\n;打印出错字段的名称是：{2}",
                    new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name,
                    Util.ReturnExceptInfo(ex), actualPropertyName));
            }
            return value;
        }
        //获取属性的值，带入处方子信息
        public string GetValue(string propertyName, DsPrescriptionDetail preInfo)
        {
            string value = "";
            try
            {
                value = preInfo.GetType().GetProperty(propertyName).GetValue(preInfo, null).ToString();
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}\r\n;打印出错字段的名称是：{2}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex), propertyName));
            }
            return value;
        }
        string GetPharmacology(string propertyName)
        {
            string value = "";
            string key = GetValue(propertyName);
            switch (key)
            {
                case "1":
                    value = "普";
                    break;
                case "2":
                    value = "抗";
                    break;
                case "3":
                    value = "化";
                    break;
                case "4":
                    value = "营";
                    break;
            }
            return value;
        }
        void PrintLine(DrawLabel di, int count, int countWidth)
        {
            int y = di.Location.Y * multipleY + (count * countWidth) + 26;
            string msg = " BAR  " + di.Location.X * multipleX + "," + y + "," + 520 + "," + 2;
            TSCLib.sendcommand(msg);
            //y = y + 4;
            //msg = " BAR  " + di.Location.X * multipleX + "," + y + "," + 130 + "," + 2;
            //TSCLib.sendcommand(msg);
        }
        void PrintBox(DrawLabel di, int count, int countWidth)
        {
            //sendcommand("BOX 10,300,300,300,5")
            //sendcommand("BOX X1,Y1,X2,Y2,5")
            int x = di.Location.X * multipleX - 10;
            int y = di.Location.Y * multipleY - 5 + (count * countWidth);
            string msg = " BOX  " + x + "," + y + "," + (x + 100) + "," + (y + 45) + "," + 3;
            TSCLib.sendcommand(msg);
        }
        void PrintDrugName(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string str = GetValue(di.Id, detail);
            // 获取旋转角度
            
            #region 添加特殊字符
            ////Extenddetail4 高危，（非高危药品0，高危药品1）高危药品菱形◆//▲
            //string strIsDanger = GetValue("ExtendDetail4", detail);
            ////有的药品中或许已经包含这些符号了；所以用不包含
            //if (strIsDanger == "1" && !str.Contains("▲"))
            //{
            //    str = "▲" + str;
            //}
            #endregion

            //List<int> firstLength = CutStringByteNumList(str, 15);
            List<int> firstLength = CutStringByteNumList(str, 30);
            int lenNum = firstLength.Count;
            if (lenNum == 0)
            {
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, str);
                //TSCLib.Instance.Windowsfont(di.Location.X * multipleX + 1, di.Location.Y * multipleY + 1 + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, str);
            }
            else if (lenNum >= 1)
            {
                string Name1 = str.Substring(0, firstLength[0]);
                string Name2 = str.Substring(firstLength[0], str.Length - firstLength[0]);
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name1);
               // TSCLib.Instance.Windowsfont(di.Location.X * multipleX + 1, di.Location.Y * multipleY + (count * countWidth) + 1, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name1);
                TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth) + 40, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name2);
               // TSCLib.Instance.Windowsfont(di.Location.X * multipleX + 1, di.Location.Y * multipleY + (count * countWidth) + 41, Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, Name2);
            }
            //else if (lenNum == 2)
            //{
            //    string Name1 = str.Substring(0, firstLength[0]);
            //    string Name2 = str.Substring(firstLength[0], firstLength[1]);
            //    //string Name3 = str.Substring(firstLength[0] + firstLength[1], str.Length - firstLength[0] - firstLength[1]);

            //    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, 0, 2, 0, di.Font.Name, Name1);
            //    TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth) + 40, Convert.ToInt32(di.Font.Size) * fontMultiple, 0, 2, 0, di.Font.Name, Name2);
            //    //TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth) + 80, Convert.ToInt32(di.Font.Size) * fontMultiple, 0, 2, 0, di.Font.Name, Name3);
            //}

            #region 判断下划线
            //PropertyInfo infoIsBranch = detail.GetType().GetProperties().FirstOrDefault(s => string.Compare(s.Name, "IsBranch", true) == 0);
            //string strIsBranch = GetValue("IsBranch", detail);
            ////整支发药为0半支或者半瓶为1
            //if (strIsBranch == "1")
            //{
            //    PrintLine(di, count, countWidth);
            //}
            #endregion
        }

        void PrintDrugSpec(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string str = GetValue(di.Id, detail);
            List<int> firstLength = CutStringByteNumList(str, 6);
            int lenNum = firstLength.Count;
            if (lenNum > 0)
            {
                str = str.Substring(0, firstLength[0]);
            }
            
            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, str);
        }
        void PrintExtendDetail1(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string str = GetValue(di.Id, detail);
            if (!string.IsNullOrEmpty(str))
            {
                string[] strs = str.Split(';');
                if (strs.Length > 0)
                {
                    int left1 = 32;
                    for (int i = 0; i < strs.Length - 1; i++)
                    {
                        int left = left1 * i;
                        string name = "PrintImage\\";
                        if (strs[i] == "避光")
                        {
                            name += "1";
                        }
                        else if (strs[i] == "高危")
                        {
                            name += "2";
                        }
                        else if (strs[i] == "冷藏")
                        {
                            name += "3";
                        }
                        else
                        {
                            name += "4";
                        }
                        PrintPCX(di.Location, name, left, count * countWidth);
                    }
                }
            }
        }
        void PrintProducerName(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string strUseQty = GetValue(di.Id, detail);
            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, strUseQty);

        }
        void PrintQuality(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string strUseQty = GetValue(di.Id, detail);

            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, strUseQty);
            //if (detail.IsBranch == "1")
            //{
            //    string str = "◆";
            //    TSCLib.Instance.Windowsfont(di.Location.X * multipleX-26, di.Location.Y * multipleY + (count * countWidth)-14, Convert.ToInt32(di.Font.Size) *5, 0, 2, 0, di.Font.Name, str);

            //}
        }
        void PrintDosage(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string strUseQty = GetValue(di.Id, detail);
            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, strUseQty);
            if (detail.IsBranch == "1")
                PrintBox(di, count, countWidth);
            //if (!detail.DrugSpec.Contains(strUseQty.Trim()))
            //     PrintBox(di, count, countWidth);
            //#region 判断下划线
            //PropertyInfo infoIsBranch = detail.GetType().GetProperties().FirstOrDefault(s => string.Compare(s.Name, "IsBranch", true) == 0);
            //string strIsBranch = GetValue("IsBranch", detail);
            ////整支发药为0半支或者半瓶为1
            //if (strIsBranch == "1")
            //{
            //    PrintLine(di, count, countWidth);
            //    //if (lenNum >= 1)//如果有下划线，也要两行
            //    //    PrintLine(di, count + 1, countWidth);
            //    //PrintBox(di, count, countWidth);
            //}
            //#endregion
        }
        void PrintDefault(DrawLabel di, DsPrescriptionDetail detail, int count, int countWidth)
        {
            string str = GetValue(di.Id, detail);
            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY + (count * countWidth), Convert.ToInt32(di.Font.Size) * fontMultiple, di.Rotation, 2, 0, di.Font.Name, str);
        }
        /// <summary>
        /// 按中文字长度分割中英混合字符串（英文算0.5位）,截取长度列表
        /// </summary>
        /// <param name="str">全部字符串</param>
        /// <param name="len">中文字数</param>
        /// <returns></returns>
        public List<int> CutStringByteNumList(string str, double len)
        {
            List<int> LineNum = new List<int>();
            if (string.IsNullOrEmpty(str))
            {
                return LineNum;
            }
            if (System.Text.Encoding.Default.GetByteCount(str) <= len * 2)
            {
                return LineNum;
            }

            int i = 0;//字节数
            int j = 0;//实际截取长度
            int k = 0;//实际截取长度2
            foreach (char newChar in str)
            {
                if ((int)newChar > 127)
                {
                    //汉字
                    i += 2;
                }
                else
                {
                    i++;
                }

                if (i <= len * 2)
                {
                    j++;
                }
                else if (i <= len * 4)
                {
                    if (k == 0)
                    {
                        LineNum.Add(j);
                    }
                    k++;
                }
                else
                {
                    LineNum.Add(k);
                    break;
                }
            }
            return LineNum;
        }

        #endregion
    }
}
