using System;
namespace Hnbc.Models
{
    [Serializable]
    //打印字段注释  
    public class DSPrintDet
    {
        //	标签字段主键
        public string PrintTemplateID { get; set; }
        //	标签字段英文名称
        public string LabelField { get; set; }
        //	标签字段中文释义
        public string FieldName { get; set; }
        //	是否为静配子表的字段(默认是0，如果时静配子表的打印字段，就是1)
        public string IsJpDetailField { get; set; }
    }
}
