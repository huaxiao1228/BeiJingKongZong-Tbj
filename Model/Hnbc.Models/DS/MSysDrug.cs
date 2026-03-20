using System;
namespace Hnbc.Models
{
    ///<summary>
	///药品信息
	///</summary>
	[Serializable]
	public partial class MSysDrug
    {
        #region 药品表格
        //	HIS药品编码
        public string HISDrugID { get; set; }
        //	药品ID
        public string DrugID { get; set; }
        //	药品条码
        public string BarCode { get; set; }
        //	药品名称
        public string DrugName { get; set; }
        //	药品规格
        public string DrugSpec { get; set; }
        //	生产厂家ID
        public string ProducerID { get; set; }
        //	药品显示单位
        public string DrugUnit { get; set; }
        //	剂型（1：盒剂  2:片剂  3:针剂 4溶媒）
        public string DrugForm { get; set; }
        //	药品类型（1：管控  2:普通）
        public int DrugType { get; set; }
        //	药品零售价格
        public decimal DrugPrice { get; set; }
        //	药品等级 1、麻  ，2、精一   ，3、精二
        public int DrugLevel { get; set; }
        //	拼音首字母
        public string FirstPY { get; set; }
        //	药品长度（如果是盒剂则表示药盒包装长度）
        public int Length { get; set; }
        //	药品宽度（如果是盒剂则表示药盒包装宽度）
        public int Width { get; set; }
        //	药品高度（如果是盒剂则表示药盒包装高度）
        public int Height { get; set; }
        //	药品图片
        public string DrugImage { get; set; }
        //	国药准字
        public string DrugGYZZ { get; set; }
        //	是否有效标识（1：有效，0：无效）
        public string IsEnable { get; set; }
        //	重量
        public int DrugWeight { get; set; }
        //	货架号
        public string LotNo { get; set; }
        //	药品供货商
        public string SupplierID { get; set; }
        //	盒装规格
        public string PackageUnit { get; set; }
        //	散装规格
        public string BulkUnit { get; set; }
        //	规格数值
        public string DrugSpecQuality { get; set; }
        //	规格英文标识
        public string BulkUnitEnglish { get; set; }
        //	药品排序（为了让医生便于找到某个药品）从0开始，依次递增
        public string DrugOrderNum { get; set; }
        //	1.贵重药;2.冰箱药两小时内使用;3.须皮试;4. 遮光（这个属性使用英文逗号拆分开）
        public string DrugAttribute { get; set; }
        #endregion 
        #region 兼容之前版本 加入
        //HIS厂家ID  
        public string HISProducerId { get; set; }
        //HIS厂家名称  
        public string ProducerName { get; set; }
        #endregion
    }
}
