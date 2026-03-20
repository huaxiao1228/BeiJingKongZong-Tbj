namespace Hnbc.DSMain.GroupModel
{
    //主药分组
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
        /// <summary>
        /// 药品规格
        /// </summary>
        public string DrugSpec { set; get; }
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
        /// <summary>
        /// 统计出来的总数
        /// </summary>
        public int TotalCountQty { set; get; }
        /// <summary>
        /// 已经贴标数量
        /// </summary>
        public int CurrentCountQty { set; get; }
        /// <summary>
        /// 批次颜色
        /// </summary>
        public string BatchColor { get; set; }
        //药架货位号
        public string ShelfNumber { get; set; }
    }
}
