using System;
using System.Collections.Generic;
using System.Linq;
using Hnbc.Models;
using Hnbc.Tools.Fpeng;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using Hnbc.DSMain.Common;
using Hnbc.Access.BusinessServer;
namespace Hnbc.DSMain
{
    /// <summary>
    /// 主程序，登录宿主类
    /// 主要的工作是，登录，权限，判断逻辑
    /// </summary>
    public class SysHcgMain
    {
        private static MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        public static MSysFramUser Login(string loginName, string pwd)
        {
            MSysFramUser sysFramUser = OwnerUser.Instance.SysListUser.FirstOrDefault(p => p.LoginName == loginName && p.PWD == pwd);
            return sysFramUser;
        }
        /// <summary>
        /// 登录成功之后，需要加载一些基础数据
        /// 1、首先需要加载本地的Menu菜单
        /// 2、加载用户权限下的菜单
        /// 3、两个集合的菜单进行匹配，成功之后直接加载图标
        /// </summary>
        /// <param name="sysFramUser"></param>
        /// <param name="loginCallBack">返回进度条的数值</param>
        /// <returns></returns>
        public static bool LoginLoad(MSysFramUser sysFramUser, Action<int> loginCallBack, MainView main, out string message)
        {
            message = "登录成功";
            loginCallBack(30);
            //该信息，启动项目已经读取过
            MSysMachine machine = OwnerUser.Instance.CurrentMachine;
            loginCallBack(40);
            OwnerUser.Instance.SysListRoleMenus = sysFramBusiness.GetMenuByUserId(sysFramUser.UserID, machine.MachineType.ToString());
            if (OwnerUser.Instance.SysListRoleMenus.Count < 1)
            {
                message = "获取权限菜单失败，请检查菜单信息。";
                return false;
            }
            loginCallBack(80);
            //加载数据，上架数据和用户信息 通过单例模式构造函数，只需要执行一次即可
            SysMemory.Instance.Start();
            //匹配菜单
            loginCallBack(90);
            ComparisonMenu(main);
            loginCallBack(95);
            return true;
        }
        public static void ComparisonMenu(MainView main)
        {
            foreach (MSysFramRoleMenu sysRoleMenu in OwnerUser.Instance.SysListRoleMenus)
            {
                Button btn = SysObserverMenu.CreateButtonTool(sysRoleMenu.IconName);
                btn.Name = "btn_" + sysRoleMenu.MenuID;
                btn.Content = sysRoleMenu.MenuName;
                btn.Tag = sysRoleMenu;
                main.AddWrapanlChildren(btn);
            }
        }
        /// <summary>
        /// 是否启用数据权限
        /// </summary>
        /// <returns></returns>
        public static bool IsPermisssion(MSysFramUser user)
        {
            Boolean isPermisssion = true;
            try
            {
                isPermisssion = true;
            }
            catch (Exception ex)
            {
                return true;
            }
            //如果启用数据权限，则需要通过机器Id，用户，本机机器Id来查询数据数据权限是否匹配。否则
            if (isPermisssion)
            {
                List<MSysDataPermission> list = sysFramBusiness.GetListMSysDataPermissionByUserId(user.UserID);
                //说明没有异常，没有获取到任何的数据权限
                if (list != null)
                {
                    // PermissionType =1 科室权限  2 表示 机柜权限
                    MSysDataPermission permission = list.FirstOrDefault(p => p.PermissionType == "2" && p.PermissionValue == OwnerUser.Instance.CurrentMachine.MachineID);
                    if (permission == null)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        /// <summary>
        /// 指纹匹配
        /// </summary>
        /// <param name="formFpengine"></param>
        /// <returns></returns>
        public static MSysFramUser ComparisonFpengin(byte[] formFpengine)
        {
            MSysFramUser sysUser = null;
            //一个用户有三个指纹，可以匹配三次。如果匹配成功，则直接使用该用户
            foreach (MSysFramUser sysFramUser in OwnerUser.Instance.SysListUser)
            {
                //指纹一
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint1) && sysFramUser.SgFingerPrint1.Trim().Length > 10)
                {
                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(sysFramUser.SgFingerPrint1)) > ConfigUtil.Instance.FpengineLevel)
                    {
                        sysUser = sysFramUser;
                        break;
                    }
                }
                //指纹二
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint2) && sysFramUser.SgFingerPrint2.Trim().Length > 10)
                {
                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(sysFramUser.SgFingerPrint2)) > ConfigUtil.Instance.FpengineLevel)
                    {
                        sysUser = sysFramUser;
                        break;
                    }
                }
                //指纹三
                if (!string.IsNullOrEmpty(sysFramUser.SgFingerPrint3) && sysFramUser.SgFingerPrint3.Trim().Length > 10)
                {
                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(sysFramUser.SgFingerPrint3)) > ConfigUtil.Instance.FpengineLevel)
                    {
                        sysUser = sysFramUser;
                        break;
                    }
                }
            }
            return sysUser;
        }
        #region 检测系统未操作时间
        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        public static long GetIdleTick()
        {
            var lastInputInfo = new LASTINPUTINFO();
            lastInputInfo.cbSize = Marshal.SizeOf(lastInputInfo);
            if (!GetLastInputInfo(ref　lastInputInfo)) return 0;
            return Environment.TickCount - (long)lastInputInfo.dwTime;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            [MarshalAs(UnmanagedType.U4)]
            public int cbSize;
            [MarshalAs(UnmanagedType.U4)]
            public uint dwTime;
        }
        #endregion
        #region 内存回收
        [DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize")]
        public static extern int SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);
        /// <summary>
        /// 释放内存
        /// </summary>
        public static void ClearMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
            }
        }
        #endregion
    }
}
