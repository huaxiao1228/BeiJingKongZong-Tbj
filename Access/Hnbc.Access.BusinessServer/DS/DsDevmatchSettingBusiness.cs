using Hnbc.Access.IServer;
using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    public class DsDevmatchSettingBusiness : Business
    {
        IDevmatchsetting server = null;
        public DsDevmatchSettingBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("DsDevmatchSettingServer")) as IDevmatchsetting;
        }
        ///<summary>
        ///增加一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool AddDevmatchSetting(DsDevmatchSetting model)
        {
            if (!server.ExistDsDevmatchSetting(model.MenstruumDrugID, model.MachineID))
            {
                return server.AddDevmatchSetting(model);
            }
            return true;
        }
        ///<summary>
        ///删除一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool DeleteDevmatchSetting(DsDevmatchSetting model)
        {
            return server.DeleteDevmatchSetting(model);
        }
        ///<summary>
        ///更新一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool UpdateDevmatchSetting(DsDevmatchSetting model)
        {
            return server.UpdateDevmatchSetting(model);
        }
        ///<summary>
        ///获取所有数据
        ///</summary>
        ///<returns></returns>
        public List<DsDevmatchSetting> GetDevmatchSettingList(string machineNo)
        {
            return server.GetDsDevmatchSettingList(machineNo);
        }
        ///<summary>
        ///获取处方详情中的溶液名称，用于配置打印机贴标参数
        ///</summary>
        ///<returns></returns>
        public List<DsDevmatchSetting> GetDatailDevmatchSetting()
        {
            return server.GetDetailDsDevmatchSetting();
        }
    }
}
