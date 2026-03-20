using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 用户详细
    /// </summary>
    [Serializable]
    public partial class MSysEmployeeDetail
    {
        public MSysEmployeeDetail()
        { }
        #region Model
        private string _sys_employeeid;
        private string _employeeid;
        private byte[] _photograph;
        private string _sgfingerprint1;
        private string _sgfingerprint2;
        private string _sgfingerprint3;
        private string _faceinfo;
        private byte[] _fb;
        private int _fbs;
        /// <summary>
        /// 
        /// </summary>
        public string sys_EmployeeID
        {
            set { _sys_employeeid = value; }
            get { return _sys_employeeid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string EmployeeID
        {
            set { _employeeid = value; }
            get { return _employeeid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public byte[] Photograph
        {
            set { _photograph = value; }
            get { return _photograph; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string SgFingerPrint1
        {
            set { _sgfingerprint1 = value; }
            get { return _sgfingerprint1; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string SgFingerPrint2
        {
            set { _sgfingerprint2 = value; }
            get { return _sgfingerprint2; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string SgFingerPrint3
        {
            set { _sgfingerprint3 = value; }
            get { return _sgfingerprint3; }
        }
        public string FaceInfo
        {
            set { _faceinfo = value; }
            get { return _faceinfo; }
        }


        public byte[] fb
        {
            set { _fb = value; }
            get { return _fb; }
        }

        public int fbs
        {
            set { _fbs = value; }
            get { return _fbs; }
        }
        #endregion Model

    }
}
