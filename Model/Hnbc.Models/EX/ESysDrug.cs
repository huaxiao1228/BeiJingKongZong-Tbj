using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
     
    /// <summary>
	/// 药品信息
	/// </summary>
	[Serializable]
	public partial class ESysDrug
	{
        public ESysDrug()
		{}
		#region Model
		private string _hisdrugid;
		private string _drugid;
		private string _barcode;
		private string _drugname;
		private string _drugspec;
		private string _producerid;
		private string _drugunit;
		private string _drugform;
		private int _drugtype;
		private decimal _drugprice;
		private int _druglevel=0;
		private string _firstpy;
		private int _length;
		private int _width;
		private int _height;
		private string _druggyzz;
		private int _drugweight;
		private string _lotno;
		/// <summary>
		/// 药品（HIS）
		/// </summary>
		public string HISDrugID
		{
			set{ _hisdrugid=value;}
			get{return _hisdrugid;}
		}
		/// <summary>
		/// 药品ID
		/// </summary>
		public string DrugID
		{
			set{ _drugid=value;}
			get{return _drugid;}
		}
		/// <summary>
		/// 条码
		/// </summary>
		public string BarCode
		{
			set{ _barcode=value;}
			get{return _barcode;}
		}
		/// <summary>
		/// 药品名称
		/// </summary>
		public string DrugName
		{
			set{ _drugname=value;}
			get{return _drugname;}
		}
		/// <summary>
		/// 药品规格
		/// </summary>
		public string DrugSPEC
		{
			set{ _drugspec=value;}
			get{return _drugspec;}
		}
		/// <summary>
		/// 厂家Id
		/// </summary>
		public string ProducerID
		{
			set{ _producerid=value;}
			get{return _producerid;}
		}

        /// <summary>
        /// 厂家名称
        /// </summary>
        public string ProducerName { set; get; }
        /// <summary>
        /// HIS厂家编号
        /// </summary>
        public string HISProducerId { set; get; }
		/// <summary>
		/// 单位
		/// </summary>
		public string DrugUnit
		{
			set{ _drugunit=value;}
			get{return _drugunit;}
		}
		/// <summary>
		/// 挤型
		/// </summary>
		public string DrugForm
		{
			set{ _drugform=value;}
			get{return _drugform;}
		}
        /// <summary>
        /// 药品类型
        ///药品类型（ 1、管控  2:普通 ）
        /// </summary>
		public int DrugType
		{
			set{ _drugtype=value;}
			get{return _drugtype;}
		}
		/// <summary>
		/// 价格
		/// </summary>
		public decimal DrugPrice
		{
			set{ _drugprice=value;}
			get{return _drugprice;}
		}
        /// <summary>
        /// 药品等级 药品等级
        ///0、未知（DrugType ==2 普通药品）
        ///1、麻
        ///2、精一
        ///3、精二
        /// </summary>
		public int DrugLevel
		{
			set{ _druglevel=value;}
			get{return _druglevel;}
		}
		/// <summary>
		/// 药品拼音
		/// </summary>
		public string FirstPY
		{
			set{ _firstpy=value;}
			get{return _firstpy;}
		}
		/// <summary>
		/// 长度
		/// </summary>
		public int Length
		{
			set{ _length=value;}
			get{return _length;}
		}
		/// <summary>
		/// 宽度
		/// </summary>
		public int Width
		{
			set{ _width=value;}
			get{return _width;}
		}
		/// <summary>
		/// 高度
		/// </summary>
		public int Height
		{
			set{ _height=value;}
			get{return _height;}
		}
	 
		/// <summary>
		/// 国药准字
		/// </summary>
		public string DrugGYZZ
		{
			set{ _druggyzz=value;}
			get{return _druggyzz;}
		}
	 
		/// <summary>
		/// 不知道
		/// </summary>
		public int DrugWeight
		{
			set{ _drugweight=value;}
			get{return _drugweight;}
		}
		/// <summary>
		/// 还是不知道
		/// </summary>
		public string LotNo
		{
			set{ _lotno=value;}
			get{return _lotno;}
		}
		#endregion Model

    }
}
