using Microsoft.Win32;
using NPOI.SS.UserModel;
using System.IO;
namespace Hnbc.Tools.Analy
{
    public class ExcelHelper
    {
        #region<<单例>>
        private static ExcelHelper instance;
        public static ExcelHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ExcelHelper();
                }
                return instance;
            }
        }
        #endregion
        /// <summary>
        /// 创建Sheet
        /// </summary>
        /// <returns></returns>
        public ISheet CreateSheet(string tableName, IWorkbook workbook)
        {
            ISheet sheet = workbook.CreateSheet(tableName);//获取第一个工作表
            return sheet;
        }
        /// <summary>
        /// 创建Row
        /// </summary>
        /// <returns></returns>
        public IRow CreateRow(ISheet sheet, int index)
        {
            IRow row = sheet.CreateRow(index);//获取工作表第一行
            return row;
        }
        /// <summary>
        /// 设置列值
        /// </summary>
        public void SetCellValue(IRow row, int index, object value)
        {
            ICell cell = row.CreateCell(index);//在行中添加一列
            if (value != null)
            {
                cell.SetCellValue(value.ToString());//设置列的内容
            }
            else
            {
                cell.SetCellValue("");//设置列的内容
            }
        }
        /// <summary>
        /// 保存文件
        /// </summary>
        public bool SaveToFile(MemoryStream ms)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Excel 文件(*.xls)|*.xls|Excel 文件(*.xlsx)|*.xlsx|所有文件(*.*)|*.*";
            if (saveFile.ShowDialog() == true)
            {
                string sFilePathName = saveFile.FileName;
                SaveToFile(ms, sFilePathName);
                return true;
            }
            return false;
        }
        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="ms"></param>
        /// <param name="fileName"></param>
        public void SaveToFile(MemoryStream ms, string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                byte[] data = ms.ToArray();
                fs.Write(data, 0, data.Length);
                fs.Flush();
                data = null;
            }
        }
    }
}
