using MahApps.Metro.Controls;
using System;
using System.Windows;
namespace Hnbc
{
    /// <summary>
    /// 控件点击事件
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public delegate void ButtonCliCk(object sender, RoutedEventArgs e);
    /// <summary>
    /// 主屏幕按钮选中事件
    /// </summary>
    /// <param name="selectedItem">选中事件</param>
    public delegate void MenuEventHandler (object sender, RoutedEventArgs e);
    /// <summary>
    /// 上下文数据结构
    /// </summary>
    public class ContainerStandard
    {
        /// <summary>
        /// 父容器
        /// </summary>
        public TransitioningContentControl OwnerControl { get; set; }
        /// <summary>
        /// 页面page
        /// </summary>
        public Object Context { get; set; }
        /// <summary>
        /// 绑定的插件
        /// </summary>
        public IPlugin Plugin { get; set; }
        /// <summary>
        /// 菜单信息
        /// </summary>
        public object Menu { get; set; }
        /// <summary>
        /// 插件菜单点击事件
        /// </summary>
        public MenuEventHandler OnClickEvent { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public string RangeWeight { set; get; }
        /// <summary>
        /// 主屏幕菜单切换使用
        /// </summary>
        /// <param name="owner">容器</param>
        /// <param name="context">上一个界面对象</param>
        /// <param name="plugin">当前显示界面对象</param>
        /// <returns></returns>
        public static ContainerStandard CreateContainer(TransitioningContentControl ownerControl, Object context, IPlugin plugin, Object menu, MenuEventHandler eventHandler)
        {
            ContainerStandard container = new ContainerStandard();
            try
            {
                container.OwnerControl = ownerControl;
                container.Context = context;
                container.Plugin = plugin;
                container.Menu = menu;
                container.OnClickEvent = eventHandler;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return container;
        }
        /// <summary>
        /// 界面跳转显示
        /// </summary>
        /// <param name="item">跳转到指定的界面</param>
        public void ActivateItem(object item)
        {
            OwnerControl.Content = item;
        }
        /// <summary>
        /// 点击返回按钮
        /// </summary>
        /// <param name="isRefresh">是否重新刷新数据(默认为false)</param>
        public void OnBacked(bool isRefresh = false)
        {
            try
            {
                if (OwnerControl == null)
                { 
                    return; 
                }
                OwnerControl.Content = Context;
                //新增功能，界面返回时，重新加载数据
                if (isRefresh == true && Context != null)
                {
                    IPlugin plugin = Context as IPlugin;
                    if (plugin != null) 
                    {
                        plugin.Refresh(); 
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
