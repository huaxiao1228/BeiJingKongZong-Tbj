namespace Hnbc.DSMain
{
    /// <summary>
    /// 专用于双指纹，单指纹登录接口
    /// </summary>
    public interface ILogin  
    {
        bool? ShowDialog();
        bool? DialogResultEx{set;get;}
    }
}
