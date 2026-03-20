using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 机柜信息
    /// </summary>
    [Serializable]
    public partial class ESysMachine
    {
        public ESysMachine()
        { }
        #region Model
        private string _machineid;
        private string _machinename;
        private int _machinetype;
        private string _machineno;
        private string _networkip;
        private string _organizationid;
        private bool _isenable = true;
        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineID
        {
            set { _machineid = value; }
            get { return _machineid; }
        }
        /// <summary>
        /// 机柜名称
        /// </summary>
        public string MachineName
        {
            set { _machinename = value; }
            get { return _machinename; }
        }
        /// <summary>
        /// 机器类型
        /// </summary>
        public int MachineType
        {
            set { _machinetype = value; }
            get { return _machinetype; }
        }
        /// <summary>
        /// 机器编号
        /// </summary>
        public string MachineNO
        {
            set { _machineno = value; }
            get { return _machineno; }
        }
        /// <summary>
        /// 网络IP
        /// </summary>
        public string NetworkIP
        {
            set { _networkip = value; }
            get { return _networkip; }
        }
        /// <summary>
        /// 科室Id
        /// </summary>
        public string OrganizationID
        {
            set { _organizationid = value; }
            get { return _organizationid; }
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

        #region "ModelEx"
        private ESysOrganization _Organization;
        /// <summary>
        /// 机器所属的机构
        /// </summary>
        public ESysOrganization Organization
        {
            get { return _Organization; }
            set
            {
                _Organization = value;
                if (value != null) { this.OrganizationID = value.OrganizationID; }
            }
        }
        #endregion
    }
}
