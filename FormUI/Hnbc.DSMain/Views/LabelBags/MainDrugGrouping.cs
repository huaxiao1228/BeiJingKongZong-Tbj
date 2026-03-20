using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.DSMain
{
    /// <summary>
    /// 主药对象分组
    /// </summary>
    public class MainDrugGroup
    {
        /// <summary>
        /// 药品名称
        /// </summary>
        public string DrugId { set; get; }
   
        /// <summary>
        /// 主药名称
        /// </summary>
        public string DrugName { set; get; }
        public string WarkAreaName { get; set; }
        /// <summary>
        /// 药品规格
        /// </summary>
        public string DrugSPEC { set; get; }
        /// <summary>
        /// 批次名称
        /// </summary>
        public string ScheduleName { set; get; }

        /// <summary>
        /// 批次ID
        /// </summary>
        public string ScheduleId { set; get; }
        /// <summary>
        /// 药理类型
        /// </summary>
        public string Pharmacology { set; get; }
        public string DocumentNumber { get; set; }
        public string Quality { get; set; }
        /// <summary>
        /// 统计出来的总数
        /// </summary>
        public int TotalCountQty { set; get; }
       
        /// <summary>
        /// 已经贴标数量
        /// </summary>
        public int CurrentCountQty { set; get; }
        public string ShelfNumber { get; set; }
        /// <summary>
        /// 批次颜色
        /// </summary>
        public string BatchColor { get; set; }
        //柜号
        public string CabinetNo { get; set; }
        /// <summary>
        /// 台号或者柜号等
        /// </summary>
        public string DoctorRemark { get; set; }
        //科室ID
        public string OrganizationId { get; set; }
        //排序
        public int DrugOrderNum { get; set; }
        public string IsHistory { get; set; }

    }

    /// <summary>
    /// 主药下的溶媒统计
    /// </summary>
    public class MenstruumGroup
    {
        //排序
        public string Index { get; set; }
        //溶媒颜色
        public string BatchColor { get; set; }
        /// <summary>
        /// 溶媒药品名称
        /// </summary>
        public string MenstruumDrugName { set; get; }
        /// <summary>
        /// 溶媒药品的Id
        /// </summary>
        public string MenstruumDrugId { set; get; }
        /// <summary>
        /// 统计出来的总数
        /// </summary>
        public int TotalCountQty { set; get; }
        /// <summary>
        /// 溶媒规格
        /// </summary>
        public string MenstruumDrugSpec { get; set; }
        /// <summary>
        /// 主药ID
        /// </summary>
        public string MainDrugId { get; set; }
        /// <summary>
        /// 主药名称
        /// </summary>
        public string MainDrugName { get; set; }
        public string WarkAreaName { get; set; }
        /// <summary>
        /// 已经贴标数量
        /// </summary>
        public int CurrentCountQty { set; get; }
        //批次名称
        public string ScheduleName { get; set; }
        //批次ID
        public string ScheduleId { get; set; }

        public int MenstruumNameOrderBy { get; set; }
        public string Pharmacology { get; set; }
        public string Quality { get; set; }
        public string IsHistory { get; set; }
    }

    public class MainDrugGroupCount
    {
        public string MainDrugName { get; set; }
        public double MainDrugCount { get; set; }
        //对应溶媒数量
        public double MenstruumCount { get; set; }
        //科室名称
        public string OrganizationName { get; set; }
        //本次已貼數量
        public int HasPrintNum { get; set; }
        //药品排序
        public int MainDrugOrderNum { get; set; }
        /// <summary>
        /// 台号
        /// </summary>
        public string DoctorRemark { get; set; }
        public string DrugId { get; set; }

    }
}
