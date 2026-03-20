using Bessil;
using Hnbc.Tools.Analy;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
namespace Hnbc.DSMain
{
    /// <summary>
    /// 报表操作帮助类
    /// </summary>
    public class ReportHelper
    {
        #region Fildes
        private static readonly Lazy<ReportHelper> lazy = new Lazy<ReportHelper>(() => new ReportHelper());
        public static ReportHelper Instance { get { return lazy.Value; } }
        #endregion
        #region "Properties"
        /// <summary>
        /// 头部数据
        /// </summary>
        Dictionary<string, object> HeadDatas { get; set; }
        /// <summary>
        /// 内容数据
        /// </summary>
        Dictionary<string, IEnumerable<object>> BodyDatas { get; set; }
        #endregion
        #region "Construntor"
        /// <summary>
        /// 私有构造函数
        /// </summary>
        private ReportHelper()
        {
            HeadDatas = new Dictionary<string, object>();
            BodyDatas = new Dictionary<string, IEnumerable<object>>();
        }
        #endregion;
        #region "Public Mehtods"
        /// <summary>
        /// 模版设计
        /// </summary>
        /// <param name="model">打印内容</param>
        public void Design(ReportBaseModel model)
        {
            BodyDatas.Clear();
            HeadDatas.Clear();
            CreateReportData(model);
            PubGetReport(model.ReportTemplateName, BodyDatas, HeadDatas, false, true);
        }
        /// <summary>
        /// 打印预览
        /// </summary>
        /// <param name="model">打印内容</param>
        public void Preview(ReportBaseModel model)
        {
            BodyDatas.Clear();
            HeadDatas.Clear();
            CreateReportData(model);
            PubGetReport(model.ReportTemplateName, BodyDatas, HeadDatas, true, false);
        }
        /// <summary>
        /// 打印
        /// </summary>
        /// <param name="model">打印内容</param>
        public void Print(ReportBaseModel model)
        {
            BodyDatas.Clear();
            HeadDatas.Clear();
            CreateReportData(model);
            PubGetReport(model.ReportTemplateName, BodyDatas, HeadDatas, false, false);
        }
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="workbook"></param>
        public void ExportWorkbook(IWorkbook workbook)
        {
            try
            {
                if (workbook == null) { return; }
                string sheetName = workbook.GetSheetName(0);
                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    stream.Flush();
                    stream.Position = 0;
                    bool ret = ExcelHelper.Instance.SaveToFile(stream);
                    if (ret) { MessageBox.Show(string.Format("{0}导出成功", sheetName), "提示"); }
                }
            }
            catch (Exception ex) { throw ex; }
            finally { if (workbook != null) { workbook.Dispose(); } }
        }
        #endregion
        #region "Private Method"
        /// <summary>
        /// 组装报表数据
        /// </summary>
        /// <param name="model"></param>
        private void CreateReportData(ReportBaseModel model)
        {
            try
            {
                AddHeadData("医院名称", "湖北省人民医院");//ConfigurationManager.AppSettings["PortName"]);
                AddHeadData("日期", DateTime.Now.ToString());
                AddHeadData("名称", model.ReportName);
                //新增自定义数据
                if (model.CustomData != null && model.CustomData.Count > 0)
                {
                    foreach (var item in model.CustomData)
                    {
                        AddHeadData(item.Key, item.Value);
                    }
                }
                //数据源
                AddBodyDatas("打印数据", model.ReportData);
            }
            catch (Exception ex) { throw ex; }
        }
        /// <summary>
        /// 添加Extend Data
        /// </summary>
        private void AddHeadData(string key, object value)
        {
            try
            {
                if (HeadDatas.Keys.Contains(key)) { HeadDatas[key] = value; }
                else { HeadDatas.Add(key, value); }
            }
            catch (Exception ex) { throw ex; }
        }
        /// <summary>
        /// 添加更多的数据源
        /// </summary>
        private void AddBodyDatas(string key, IEnumerable<object> value)
        {
            try
            {
                if (BodyDatas.Keys.Contains(key)) { BodyDatas[key] = value; }
                else { BodyDatas.Add(key, value); }
            }
            catch (Exception ex) { throw ex; }
        }
        #endregion
        #region 打印数据
        private static string templatePath = AppDomain.CurrentDomain.BaseDirectory + @"ReportTemplate\";
        /// <summary>
        /// 通过表名称打印数据
        /// </summary>
        /// <param name="tablename">数据表名称</param>
        /// <param name="data">打印数据</param>
        /// <param name="wellname">附加数据</param>
        /// <param name="isPreview">是否预览</param>
        /// <param name="isDesign">是否设计报表</param>
        /// <returns></returns>
        public static bool PubGetReport(string tablename,
            Dictionary<string, IEnumerable<object>> bodyValue,
            Dictionary<string, object> headValue, bool isPreview, bool isDesign)
        {
            Report rp = new Report();//创建报表对象
            string path = CheckPath(rp, tablename);
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }
            if (!isDesign && bodyValue.Count == 0)
            {
                return false;
            }
            try
            {
                rp.Load(path);//加载打印模板
                if (bodyValue.Count > 0)
                {
                    foreach (var item in bodyValue)
                    {
                        rp.RegisterData(item.Value, item.Key);//加载打印数据
                    }
                }
                if (headValue != null)
                {
                    foreach (var item in headValue)
                    {
                        rp.SetParameterValue(item.Key, item.Value);//自定义参数传递
                    }
                }
                //打印模板设计
                if (isDesign) { return rp.Design(); }
                rp.Prepare();
                if (isPreview) { rp.ShowPrepared(false); }//打印预览
                else
                {
                    rp.PrintSettings.ShowDialog = false;
                    rp.PrintPrepared();
                }//直接打印
                return rp.IsPrinted;//返回是否传输到打印机
            }
            catch (Exception ex)
            {
                string me = ex.Message;
                return false;
            }
            finally { }
        }
        /// <summary>
        /// 检查该表对应的报表模板是否存在
        /// </summary>
        private static string CheckPath(Report rp, string tablename)
        {
            string path = "";
            if (string.IsNullOrEmpty(tablename))
            {
                return "";
            }
            else
            {
                path = string.Format("{0}{1}.frx", templatePath, tablename);
                if (!File.Exists(path))
                {
                    //  CMessageBox.Show("打印模板不存在");
                    rp.Save(path);
                    return path;
                }
                else { return path; }
            }
        }
        #endregion
    }
}
