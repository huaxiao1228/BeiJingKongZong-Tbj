using System;
using System.Reflection;
namespace Hnbc.Access.BusinessServer
{
    public class Business
    {
        ///<summary>
        ///程序集
        ///</summary>
        public Assembly MyAssembly { set; get; }
        ///<summary>
        ///DB程序集名称
        ///</summary>
        private const string DBSERVER_NAME = "Hnbc.Access.DbServer";
        ///<summary>
        ///WCF程序集体名称
        ///</summary>
        private const string WCFSERVER_NAME = "Hnbc.Access.WCFClientServer";
        ///<summary>
        ///构造函数
        ///</summary>
        public Business()
        {
            string patch = "";
            if (true)
            {
                patch = DBSERVER_NAME + ".dll";
            }
            else
            {
                patch = WCFSERVER_NAME + ".dll";
            }
            //以下代码用反射动态加载程序集来处理不能手动添加相同命名类库引用的问题加载程序集   
            string mapPath = AppDomain.CurrentDomain.BaseDirectory;
            MyAssembly = Assembly.LoadFrom(mapPath + patch);
        }
        ///<summary>
        ///获取完整的类名
        ///</summary>
        ///<param name="className">类名称，字符串，一般与接口相同名称</param>
        ///<returns></returns>
        public string GetClassName(string className)
        {
            if (true )
            {
                return string.Format("{0}.{1}", DBSERVER_NAME, className);
            }
            else
            {
                return string.Format("{0}.{1}", WCFSERVER_NAME, className);
            }
        }
    }
}
