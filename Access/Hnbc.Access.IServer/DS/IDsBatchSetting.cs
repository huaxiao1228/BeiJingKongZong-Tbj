using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.IServer.DS
{
    public interface IDsBatchSetting
    {
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="batchId"></param>
        ///<returns></returns>
        bool ExistBatchSetting(string batchId);
        ///<summary>
        ///增加一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool AddBatchSetting(DsBatchSetting model);
        ///<summary>
        ///修改一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool UpdateBatchSetting(DsBatchSetting model);
        ///<summary>
        ///删除一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool DeteleBatchSetting(DsBatchSetting model);
        ///<summary>
        ///获取所有记录
        ///</summary>
        ///<returns></returns>
        List<DsBatchSetting> GetBatchSettingDatas();
        ///<summary>
        ///获取
        ///</summary>
        ///<returns></returns>
        List<DsBatchSetting> GetPrecBatchSettingDatas();
    }
}
