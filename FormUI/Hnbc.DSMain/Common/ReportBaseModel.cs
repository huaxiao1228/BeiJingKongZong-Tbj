using System.Collections.Generic;
namespace Hnbc.DSMain
{
    /// <summary>
    /// 报表参数基类
    /// </summary>
    public class ReportBaseModel
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ReportBaseModel()
        {
            this.CustomData = new Dictionary<string, object>();
        }
        /// <summary>
        /// 报表模版名称
        /// </summary>
        public string ReportTemplateName { get; set; }
        /// <summary>
        ///报表名称（暂未使用）
        /// </summary>
        public string ReportName { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public string Width { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public string Heigth { get; set; }
        /// <summary>
        /// 查询的数据
        /// </summary>
        public IEnumerable<object> ReportData { get; set; }
        /// <summary>
        /// 用户自定义数据
        /// </summary>
        public IDictionary<string, object> CustomData { get; set; }
    }
}
