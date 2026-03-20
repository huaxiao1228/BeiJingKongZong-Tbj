using System;
namespace Hnbc.Models
{
	/// <summary>
	/// sys_role:实体类(属性说明自动提取数据库字段的描述信息)
	/// </summary>
	[Serializable]
	public partial class MSysRole
	{
        public MSysRole()
		{}
		#region Model
		private string _roleid;
        private string _rolename;
        private int _machinetype;
		private int  _roletype;
		private int  _rolelevel;
        private string _description;
        private bool _isenable = true;
		/// <summary>
		/// 
		/// </summary>
		public string RoleID
		{
			set{ _roleid=value;}
			get{return _roleid;}
		}
		/// <summary>
		/// 
		/// </summary>
		public string RoleName
		{
			set{ _rolename=value;}
			get{return _rolename;}
		}
        /// <summary>
        /// 
        /// </summary>
        public int MachineType
        {
            set { _machinetype = value; }
            get { return _machinetype; }
        }
		/// <summary>
		/// 
		/// </summary>
		public int  RoleType
		{
			set{ _roletype=value;}
			get{return _roletype;}
		}
		/// <summary>
		/// 
		/// </summary>
		public int  RoleLevel
		{
			set{ _rolelevel=value;}
			get{return _rolelevel;}
		}
		/// <summary>
		/// 
		/// </summary>
		public string Description
		{
			set{ _description=value;}
			get{return _description;}
		}
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable
        {
            set { _isenable = value; }
            get { return _isenable; }
        }

        public bool IsSelect
        {
            set;
            get;
        }
		
		#endregion Model

	}
}

