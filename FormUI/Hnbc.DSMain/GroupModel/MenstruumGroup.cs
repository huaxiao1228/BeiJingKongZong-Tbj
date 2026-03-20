namespace Hnbc.DSMain.GroupModel
{
    public class MenstruumGroup
    {
        //排序
        public string Index { get; set; }
        //溶媒颜色
        public string BatchColor { get; set; }
        // 溶媒药品名称
        public string MenstruumDrugName { set; get; }
        //溶媒药品的Id
        public string MenstruumDrugID { set; get; }
        // 统计出来的总数
        public int TotalCountQty { set; get; }
        // 溶媒规格
        public string MenstruumDrugSpec { get; set; }
        //主药ID
        public string MainDrugId { get; set; }
        //已经贴标数量
        public int CurrentCountQty { set; get; }
        //批次名称
        public string ScheduleName { get; set; }
        //批次ID
        public string ScheduleId { get; set; }
        //溶媒排序
        public int MenstruumNameOrderBy { get; set; }
    }
}
