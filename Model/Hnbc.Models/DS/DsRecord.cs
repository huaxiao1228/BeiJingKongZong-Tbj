using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Hnbc.Models
{
    [Serializable]
    public class DsRecord
    {
        //	记录ID
        public string RecordID { get; set; }
        //	处方详情ID
        public string PrescriptionID { get; set; }
        //	药品Id
        public string DrugID { get; set; }
        //	贴标队列ID
        public string LabelID { get; set; }
        //	批号
        public string BatchName { get; set; }
        //	贴标状态
        public string LabelState { get; set; }
        //	贴标时间
        public DateTime CreateTime { get; set; }
        //	操作人ID
        public string OpUserID { get; set; }
        //打印编号（用于医生进行补贴查询）
        public string PrintNum { get; set; }
        public bool IsCheck { get; set; }
        //条码号
        public string LabelBarCode { get; set; }
        #region 兼容加入进去
        //床号
        public string BedNo { get; set; }
        //机构名称
        public string OrganizationName { get; set; }
        //病人名称
        public string PatientName { get; set; }
        //病人年龄
        public string PatientAge { get; set; }
        //药品名称
        public string DrugName { get; set; }
        //药品规格
        public string DrugSpec { get; set; }
        //工作人员名称
        public string EmployeeName { get; set; }
        #endregion 
    }
}
