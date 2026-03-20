using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
namespace Hnbc.DSMain
{
    public class OwnerUser
    {
        #region 单例模式
        private static OwnerUser instance;
        private static object _lock = new object();
        private string localIPAddress;

        public static OwnerUser Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new OwnerUser();
                        }
                    }
                }
                return instance;
            }
        }
        #endregion
        // 所有用户数据
        public BindingListView<MSysFramUser> SysListUser { get; set; }
        //当前登录用户
        public MSysFramUser CurrentLoginUser { get; set; }
        // 当前第二个用户，用户很是奇葩。
        public MSysFramUser CurrentLoginUserII { get; set; }
        // 当前机器类型
        public MSysMachine CurrentMachine { get; set; }
        //设备信息
        public List<MSysMachine> MachineDatas { get; set; }
        // 权限菜单数据
        public List<MSysFramRoleMenu> SysListRoleMenus { get; set; }
        // 获取医院信息
        public MSysOrganization SysOrganization { set; get; }
        //临时的登录判断用的登录用户，注销时需要清空
        public MSysFramUser UserLoginTempI { set; get; }
        // 临时的登录判断用的登录用户，注销时需要清空
        public MSysFramUser UserLoginTempII { set; get; }
        // 见证人
        public MSysFramUser WitnessUser { set; get; }
        private BindingListView<MSysFramUser> sysListEmployeeUser = new BindingListView<MSysFramUser>();
        /// <summary>
        /// 所有用户数据,包括没有账号的人员
        /// </summary>
        public BindingListView<MSysFramUser> SysListEmployeeUser
        {
            get { return sysListEmployeeUser; }
            set { sysListEmployeeUser = value; }
        }

        /// <summary>
        /// 初始化本地IP地址
        /// </summary>
        private void InitializeLocalIPAddress()
        {
            try
            {
                // 获取主机名
                string hostName = Dns.GetHostName();

                // 获取所有IP地址
                IPAddress[] addresses = Dns.GetHostAddresses(hostName);

                // 优先获取IPv4地址
                foreach (IPAddress address in addresses)
                {
                    if (address.AddressFamily == AddressFamily.InterNetwork) // IPv4
                    {
                        localIPAddress = address.ToString();
                        return;
                    }
                }

                // 如果没有IPv4地址，获取第一个可用的IP地址
                if (addresses.Length > 0)
                {
                    localIPAddress = addresses[0].ToString();
                }
                else
                {
                    localIPAddress = "127.0.0.1"; // 默认回环地址
                }
            }
            catch (Exception ex)
            {
                // 如果获取IP失败，使用默认值
                localIPAddress = "127.0.0.1";
                // 这里可以记录日志
                System.Diagnostics.Debug.WriteLine($"获取本地IP地址失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取本地IP地址（外部调用方法）
        /// </summary>
        /// <returns>本地IP地址字符串</returns>
        public string GetLocalIPAddress()
        {
            return localIPAddress;
        }

        /// <summary>
        /// 重新获取本地IP地址（如果需要刷新IP）
        /// </summary>
        public void RefreshLocalIPAddress()
        {
            InitializeLocalIPAddress();
        }
    }
}
