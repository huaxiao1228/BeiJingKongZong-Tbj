using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 此类来自视图 View_SysFramUser 
    /// 主要用于程序启动登录
    /// 查询User相关信息
    /// </summary>
    [Serializable]
    public class MSysFramUser
    {
        public MSysFramUser()
        { }
        #region Model
        private string _employeeid;
        private string _loginname;
        private string _pwd;
        private string _userid;
        private string _roleid;
        private int _age;
        private string _email;
        private string _employeename;
        private string _hisemployeeid;
        private bool _isenable = false;
        private string _jobtitle;
        private string _organizationid;
        private string _phone;
        private string _sex;
        private string _tel;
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
        public string EmployeeID
        {
            set { _employeeid = value; }
            get { return _employeeid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string LoginName
        {
            set { _loginname = value; }
            get { return _loginname; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string PWD
        {
            set { _pwd = value; }
            get { return _pwd; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string UserID
        {
            set { _userid = value; }
            get { return _userid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string RoleID
        {
            set { _roleid = value; }
            get { return _roleid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public int Age
        {
            set { _age = value; }
            get { return _age; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string Email
        {
            set { _email = value; }
            get { return _email; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string EmployeeName
        {
            set { _employeename = value; }
            get { return _employeename; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string HISEmployeeID
        {
            set { _hisemployeeid = value; }
            get { return _hisemployeeid; }
        }
        public byte[] dzqm { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IsEnable
        {
            set { _isenable = value; }
            get { return _isenable; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string JobTitle
        {
            set { _jobtitle = value; }
            get { return _jobtitle; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string OrganizationID
        {
            set { _organizationid = value; }
            get { return _organizationid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string Phone
        {
            set { _phone = value; }
            get { return _phone; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string Sex
        {
            set { _sex = value; }
            get { return _sex; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string Tel
        {
            set { _tel = value; }
            get { return _tel; }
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
