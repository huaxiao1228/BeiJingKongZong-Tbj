using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Hnbc.Access.IServer
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMSysEmployee
    {
        List<MSysFramUser> GetSysFramUsers(string strWhere);
        List<MSysDoctor> GetMSysDoctorList(string strWhere);
        /// <summary>
        /// 获取所有用户，包括没有账号的用户
        /// </summary>
        /// <returns></returns>
        List<MSysFramUser> GetSysFramUserList(string strWhere);

        //DataSet GetSysEmployeeList(string strWhere);
        /// <summary>
        /// 添加一个用户。
        /// </summary>
        /// <returns></returns>
        bool AddSysEmployee(MSysEmployee model);
        /// <summary>
        /// 更新人脸数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="length"></param>
        /// <param name="bs"></param>
        /// <returns></returns>
        bool UpdUserInfo(string id, int length, byte[] bs);
        /// <summary>
        /// 添加用户子表
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <returns></returns>
        bool AddSysEmployeeDetail(string EmployeeID);
        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <returns></returns>
        bool ExistsEmployeeDetail(string EmployeeID);
    }
}
