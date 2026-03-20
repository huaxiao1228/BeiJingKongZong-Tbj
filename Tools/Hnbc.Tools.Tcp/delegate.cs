using Beetle;
namespace Hnbc.Tools.Tcp
{
    /// <summary>
    /// 委托接受数据
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void Receive(object sender, ChannelReceiveEventArgs e);
    /// <summary>
    /// 委托：链接主动断开
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void ChannelDisposed(object sender, ChannelDisposedEventArgs e);
    /// <summary>
    /// 委托：客户端链接出问题了
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void ChannelError(object sender, ChannelErrorEventArgs e);
    /// <summary>
    /// 链接成功
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void ChannelConnected(object sender, ChannelEventArgs e);
    /// <summary>
    /// 客户端连接成功
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="?"></param>
    public delegate void CleintChannelConnected(object sender,  TcpServer e);
}
