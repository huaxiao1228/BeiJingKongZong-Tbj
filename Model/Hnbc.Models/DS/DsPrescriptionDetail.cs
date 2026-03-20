using System;
namespace Hnbc.Models
{
    [Serializable]
    //处方子表
    public class DsPrescriptionDetail : DsPrescription
    {
        #region 最新子表必须属性
        //处方明细表子ID
        public string DetailID { get; set; }
        // 药品的类型，“溶媒”还是“主药”。【0.溶媒,1主药】（“0”，“1”）
        public int IsMenstruum { get; set; }
        //药品编码
        public string DrugID { get; set; }
        //药品名称
        public string DrugName { get; set; }
        //药品规格
        public string DrugSpec { get; set; }
        //药品厂家ID
        public string ProducerID { get; set; }
        //药品厂家名称
        public string ProducerName { get; set; }
        //剂量
        public string Dosage { get; set; }
        //数量（含有相应的单位）
        public string Quality { get; set; }
        //用药提示
        public string MedicineTip { get; set; }
        //是否是整支发药
        public string IsBranch { get; set; }
        //溶媒滴速
        public string DrippingSpeed { get; set; }
        //药品药理分类
        public string DrugPharmacology { get; set; }
        //预留1
        public string ExtendDetail1 { get; set; }
        //预留2
        public string ExtendDetail2 { get; set; }
        //预留3
        public string ExtendDetail3 { get; set; }
        //预留4
        public string ExtendDetail4 { get; set; }
        //预留5
        public string ExtendDetail5 { get; set; }
        //预留6
        public string ExtendDetail6 { get; set; }
        public string DrugGYZZ { get; set; }
        //药品规格数值
        public string DrugSpecQuality { get; set; }
        //规格英文标识
        public string BulkUnitEnglish { get; set; }
        public int IsVision { get; set; }
        public string DocumentNumber { get; set; }
        #endregion
        #region  兼容以前需要添加的属性(深圳儿童医院，宿迁人民，孝感中心，郑大附院，阳江医院，昆明儿童)
        //打印药品属性
        public string PrintDrugAttribute { get; set; }
        //盒装数量
        public string PackageUnit { get; set; }
        #endregion
    }
}
