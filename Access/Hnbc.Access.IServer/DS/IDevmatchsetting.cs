using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    public interface IDevmatchsetting
    {
        ///<summary>
        ///增加一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool AddDevmatchSetting(DsDevmatchSetting model);
        ///<summary>
        ///删除一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool DeleteDevmatchSetting(DsDevmatchSetting model);
        ///<summary>
        ///更新一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool UpdateDevmatchSetting(DsDevmatchSetting model);
        ///<summary>
        ///获取所有配置参数
        ///</summary>
        ///<returns></returns>
        List<DsDevmatchSetting> GetDsDevmatchSettingList(string machineNo);
        ///<summary>
        ///药品列表中获取贴标机样式
        ///</summary>
        ///<returns></returns>
        List<DsDevmatchSetting> GetDetailDsDevmatchSetting();
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="ScheduleID"></param>
        ///<returns></returns>
        bool ExistDsDevmatchSetting(string ScheduleID, string machineId);
    }
}
