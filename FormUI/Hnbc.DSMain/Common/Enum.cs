using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Hnbc.DSMain.Common
{
    public delegate void AccSuccessAndFailureEvgs(SuccessFailureEvgs evgs);
    /// <summary>
    /// 委托
    /// </summary>
    /// <param name="evgs"></param>
    public delegate void SuccessAndFailureEvgs(SuccessFailureEvgs evgs);
    /// <summary>
    /// 成功与失败
    /// </summary>
    public enum SuccessFailureEvgs
    {
        /// <summary>
        /// 成功（在手术取药界面 表示新增药品）
        /// </summary>
        Success = 1,
        /// <summary>
        /// 失败（在手术取药界面 表示新增套餐药品）
        /// </summary>
        Failure = 2
    }
}
