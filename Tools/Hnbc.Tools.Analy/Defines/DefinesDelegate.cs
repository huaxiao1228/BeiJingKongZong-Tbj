using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Hnbc.Tools.Analy
{
    /// <summary>
    /// 委托，检查数据库连接状态
    /// </summary>
    /// <param name="connState">数据库连接状态（参照）</param>
    /// <remarks>connectionState值：
    /// Closed = 0:连接处于关闭状态
    /// Open = 1：连接处于打开状态
    /// Connecting = 2：连接对象正在与数据源连接。（该值是为此产品的未来版本保留的。）
    /// Executing = 4：连接对象正在执行命令。（该值是为此产品的未来版本保留的。）
    /// Fetching = 8：连接对象正在检索数据。（该值是为此产品的未来版本保留的。）
    /// Broken： 与数据源的连接中断。只有在连接打开之后才可能发生这种情况。可以关闭处于这种状态的连接，然后重新打开。（该值是为此产品的未来版本保留的。）    
    /// </remarks>
    public delegate void DBConnStateChangedHander(int connectionState);
}
