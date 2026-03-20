using System;
namespace Hnbc
{
    public interface IPlugin
    {
        /// <summary>
        /// 上下文
        /// </summary>
        ContainerStandard ParentContainer { get; set; }
        /// <summary>
        /// 插件构造方法完成，界面显示前触发
        /// </summary>
        void Initialize();
        /// <summary>
        /// 插件构造方法，界面刷新
        /// </summary>
        void Refresh();
        /// <summary>
        /// 用于停止界面上所有的操作，如果界面上存在线程之类后台操作，则停止
        /// </summary>
        void Stop();
        /// <summary>
        /// 界面销毁
        /// </summary>
        void Destory();
        /// <summary>
        ///  接收到的消息
        /// </summary>
        /// <param name="obj">消息体</param>
        /// <returns>是否发送成功</returns>
        void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null);
        /// <summary>
        /// 实现该类的名称，自定义
        /// </summary>
        /// <returns></returns>
        string GetName();
    }
}
