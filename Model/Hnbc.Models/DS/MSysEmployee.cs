using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hnbc.Models
{
    [Serializable]
    public partial class MSysEmployee
    {
        public MSysEmployee()
        { }
        #region Model
        private string _employeeid;
        private string _hisemployeeid;
        private string _employeename;
        private string _age;
        private string _sex;
        private string _phone;
        private string _email;
        private string _tel;
        private string _organizationid;
        private string _jobtitle;
        private bool _isenable = true;


        /// <summary>
        /// 职员Id
        /// </summary>
        public string EmployeeID
        {
            set { _employeeid = value; }
            get { return _employeeid; }
        }
        /// <summary>
        /// HIS职员Id
        /// </summary>
        public string HISEmployeeID
        {
            set { _hisemployeeid = value; }
            get { return _hisemployeeid; }
        }
        /// <summary>
        /// 姓名
        /// </summary>
        public string EmployeeName
        {
            set { _employeename = value; }
            get { return _employeename; }
        }
        /// <summary>
        /// 年龄
        /// </summary>
        public string Age
        {
            set { _age = value; }
            get { return _age; }
        }
        /// <summary>
        /// 性别
        /// </summary>
        public string Sex
        {
            set { _sex = value; }
            get { return _sex; }
        }
        /// <summary>
        /// 手机电话
        /// </summary>
        public string Phone
        {
            set { _phone = value; }
            get { return _phone; }
        }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email
        {
            set { _email = value; }
            get { return _email; }
        }
        /// <summary>
        /// 电话
        /// </summary>
        public string Tel
        {
            set { _tel = value; }
            get { return _tel; }
        }
        /// <summary>
        /// 部门
        /// </summary>
        public string OrganizationID
        {
            set { _organizationid = value; }
            get { return _organizationid; }
        }
        /// <summary>
        /// 职务头衔，与角色没有任何关系
        /// </summary>
        public string JobTitle
        {
            set { _jobtitle = value; }
            get { return _jobtitle; }
        }


        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable
        {
            set { _isenable = value; }
            get { return _isenable; }
        }
        #endregion Model

        //#region "ModelEx"
        //private SysOrganization _organization;
        ///// <summary>
        ///// 职员所属的组织
        ///// </summary>
        //public SysOrganization Organization
        //{
        //    get { return _organization; }
        //    set { _organization = value; }
        //}

        //private SysEmployeeDetail _employeeDetail;
        ///// <summary>
        ///// 职员详情列表
        ///// </summary>
        //public SysEmployeeDetail EmployeeDetail
        //{
        //    get { return _employeeDetail; }
        //    set { _employeeDetail = value; }
        //}
        //#endregion

    }
}
