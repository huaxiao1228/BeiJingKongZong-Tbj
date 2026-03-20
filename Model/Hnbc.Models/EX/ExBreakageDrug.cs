using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 报损记录实体
    /// </summary>
    [Serializable]
    public partial class ExBreakageDrug
    {
        public ExBreakageDrug()
        { }
        #region Model
        private string _breakageid;
        private string _takingid;
        private string _drawerid;
        private string _drugid;
        private string _batchid;
        private int _qty;
        private string _reason;
        private DateTime _optime;
        private string _opuseri;
        private string _opuserii;
        private string _extend1;
        private string _extend2;
        private string _extend3;
        /// <summary>
        /// 报损Id
        /// </summary>
        public string BreakageId
        {
            set { _breakageid = value; }
            get { return _breakageid; }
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
        /// 药品Id
        /// </summary>
        public string DrugID
        {
            set { _drugid = value; }
            get { return _drugid; }
        }
        /// <summary>
        /// 批号Id
        /// </summary>
        public string BatchID
        {
            set { _batchid = value; }
            get { return _batchid; }
        }
        /// <summary>
        /// 报损数量
        /// </summary>
        public int Qty
        {
            set { _qty = value; }
            get { return _qty; }
        }
        /// <summary>
        /// 报损原因
        /// </summary>
        public string Reason
        {
            set { _reason = value; }
            get { return _reason; }
        }
        /// <summary>
        /// 报损时间
        /// </summary>
        public DateTime OpTime
        {
            set { _optime = value; }
            get { return _optime; }
        }
        /// <summary>
        /// 报损人员
        /// </summary>
        public string OpUserI
        {
            set { _opuseri = value; }
            get { return _opuseri; }
        }
        /// <summary>
        /// 报损第二人
        /// </summary>
        public string OpUserII
        {
            set { _opuserii = value; }
            get { return _opuserii; }
        }
        /// <summary>
        /// 扩展1
        /// </summary>
        public string Extend1
        {
            set { _extend1 = value; }
            get { return _extend1; }
        }
        /// <summary>
        /// 扩展2
        /// </summary>
        public string Extend2
        {
            set { _extend2 = value; }
            get { return _extend2; }
        }
        /// <summary>
        /// 扩展3
        /// </summary>
        public string Extend3
        {
            set { _extend3 = value; }
            get { return _extend3; }
        }
        #endregion Model

    }
}
