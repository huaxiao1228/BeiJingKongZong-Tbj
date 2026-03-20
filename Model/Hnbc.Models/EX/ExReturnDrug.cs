using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 退药记录表
    /// </summary>
    [Serializable]
    public partial class ExReturnDrug
    {
        public ExReturnDrug()
        { }
        #region Model
        private string _returnid;
        private string _takingid;
        private string _drawerid;
        private string _drugid;
        private string _batchid;
        private int _qty = 0;
        private DateTime _optime;
        private string _opuseri;
        private string _opuserii;
        private string _extend1;
        private string _extend2;
        private string _extend3;
        /// <summary>
        /// 退药Id
        /// </summary>
        public string ReturnId
        {
            set { _returnid = value; }
            get { return _returnid; }
        }
        /// <summary>
        /// 取药记录Id
        /// </summary>
        public string TakingId
        {
            set { _takingid = value; }
            get { return _takingid; }
        }
        /// <summary>
        /// 药盒Id
        /// </summary>
        public string DrawerId
        {
            set { _drawerid = value; }
            get { return _drawerid; }
        }
        /// <summary>
        /// 药品ID
        /// </summary>
        public string DrugId
        {
            set { _drugid = value; }
            get { return _drugid; }
        }
        /// <summary>
        /// 药品批号
        /// </summary>
        public string BatchId
        {
            set { _batchid = value; }
            get { return _batchid; }
        }
        /// <summary>
        /// 退药数量
        /// </summary>
        public int Qty
        {
            set { _qty = value; }
            get { return _qty; }
        }
        /// <summary>
        /// 退药时间
        /// </summary>
        public DateTime OpTime
        {
            set { _optime = value; }
            get { return _optime; }
        }
        /// <summary>
        /// 退药人
        /// </summary>
        public string OpUserI
        {
            set { _opuseri = value; }
            get { return _opuseri; }
        }
        /// <summary>
        /// 退药第二人
        /// </summary>
        public string OpUserII
        {
            set { _opuserii = value; }
            get { return _opuserii; }
        }
        /// <summary>
        /// 备注扩展1
        /// </summary>
        public string Extend1
        {
            set { _extend1 = value; }
            get { return _extend1; }
        }
        /// <summary>
        /// 备注扩展2
        /// </summary>
        public string Extend2
        {
            set { _extend2 = value; }
            get { return _extend2; }
        }
        /// <summary>
        /// 备注扩展3
        /// </summary>
        public string Extend3
        {
            set { _extend3 = value; }
            get { return _extend3; }
        }
        #endregion Model
    }
}
