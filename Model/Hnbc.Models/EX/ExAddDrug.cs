using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{

 
    /// <summary>
	/// 小柜加药记录
	/// </summary>
	[Serializable]
	public partial class ExAddDrug
	{
        public ExAddDrug()
		{}
		#region Model
		private string _addid=Guid.NewGuid().ToString("N");
		private string _drawerid;
		private string _drugid;
		private string _batchid;
		private int _qty=0;
        private DateTime _optime;
		private string _opuseri;
		private string _opuserii;
        private string machineId;
		private string _extend1;
		private string _extend2;
		private string _extend3;
		/// <summary>
		/// 加药Id
		/// </summary>
		public string AddId
		{
			set{ _addid=value;}
			get{return _addid;}
		}
		/// <summary>
		/// 药盒Id
		/// </summary>
		public string DrawerId
		{
			set{ _drawerid=value;}
			get{return _drawerid;}
		}
		/// <summary>
		/// 药品Id
		/// </summary>
		public string DrugId
		{
			set{ _drugid=value;}
			get{return _drugid;}
		}
		/// <summary>
		/// 药品批号Id
		/// </summary>
		public string BatchId
		{
			set{ _batchid=value;}
			get{return _batchid;}
		}
		/// <summary>
		/// 数量
		/// </summary>
		public int Qty
		{
			set{ _qty=value;}
			get{return _qty;}
		}
		/// <summary>
		/// 加药时间
		/// </summary>
		public DateTime OpTime
		{
			set{ _optime=value;}
			get{return _optime;}
		}
		/// <summary>
		/// 第一用户人
		/// </summary>
		public string OpUserI
		{
			set{ _opuseri=value;}
			get{return _opuseri;}
		}
		/// <summary>
		/// 第二用户人
		/// </summary>
		public string OpUserII
		{
			set{ _opuserii=value;}
			get{return _opuserii;}
		}

        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineId
        {
            get { return machineId; }
            set { machineId = value; }
        }
		/// <summary>
		/// 扩展1
		/// </summary>
		public string Extend1
		{
			set{ _extend1=value;}
			get{return _extend1;}
		}
		/// <summary>
        /// 扩展2
		/// </summary>
		public string Extend2
		{
			set{ _extend2=value;}
			get{return _extend2;}
		}
		/// <summary>
        ///  扩展3
		/// </summary>
		public string Extend3
		{
			set{ _extend3=value;}
			get{return _extend3;}
		}
		#endregion Model

    }
}
