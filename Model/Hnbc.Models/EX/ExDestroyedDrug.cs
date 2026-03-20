using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
	/// <summary>
	/// 余液销毁
	/// </summary>
	[Serializable]
	public partial class ExDestroyedDrug
	{
        public ExDestroyedDrug()
		{}
		#region Model
		private string _destructionid;
		private string _takingid;
		private string _drawerid;
		private string _drugid;
		private string _batchid;
		private decimal _qty=0M;
		private DateTime _optime;
		private string _opuseri;
		private string _opuserii;
		private string _extend1;
		private string _extend2;
		private string _extend3;
		/// <summary>
		/// 余液销毁数量
		/// </summary>
		public string DestructionId
		{
			set{ _destructionid=value;}
			get{return _destructionid;}
		}
		/// <summary>
		/// 取药Id
		/// </summary>
		public string TakingId
		{
			set{ _takingid=value;}
			get{return _takingid;}
		}
		/// <summary>
		/// 取药药盒Id
		/// </summary>
		public string DrawerId
		{
			set{ _drawerid=value;}
			get{return _drawerid;}
		}
		/// <summary>
		/// 取药药品Id
		/// </summary>
		public string DrugId
		{
			set{ _drugid=value;}
			get{return _drugid;}
		}
		/// <summary>
		/// 批号Id
		/// </summary>
		public string BatchId
		{
			set{ _batchid=value;}
			get{return _batchid;}
		}
		/// <summary>
		/// 余液销毁量
		/// </summary>
		public decimal Qty
		{
			set{ _qty=value;}
			get{return _qty;}
		}
		/// <summary>
		/// 销毁时间
		/// </summary>
		public DateTime OpTime
		{
			set{ _optime=value;}
			get{return _optime;}
		}
		/// <summary>
		/// 销毁人
		/// </summary>
		public string OpUserI
		{
			set{ _opuseri=value;}
			get{return _opuseri;}
		}
		/// <summary>
		/// 销毁第二人
		/// </summary>
		public string OpUserII
		{
			set{ _opuserii=value;}
			get{return _opuserii;}
		}
		/// <summary>
		/// 扩展字段1
		/// </summary>
		public string Extend1
		{
			set{ _extend1=value;}
			get{return _extend1;}
		}
		/// <summary>
        /// 扩展字段2
		/// </summary>
		public string Extend2
		{
			set{ _extend2=value;}
			get{return _extend2;}
		}
		/// <summary>
        /// 扩展字段3
		/// </summary>
		public string Extend3
		{
			set{ _extend3=value;}
			get{return _extend3;}
		}
		#endregion Model


    }
}
