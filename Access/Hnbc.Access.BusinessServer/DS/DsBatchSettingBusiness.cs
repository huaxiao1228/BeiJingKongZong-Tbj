using Hnbc.Access.IServer.DS;
using Hnbc.Models;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    public class DsBatchSettingBusiness : Business
    {
        IDsBatchSetting server = null;
        public DsBatchSettingBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("DsBatchSettingServer")) as IDsBatchSetting;
        }
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="batchNo"></param>
        ///<returns></returns>
        public bool ExistBatchSetting(string batchNo)
        {
            return server.ExistBatchSetting(batchNo);
        }
        ///<summary>
        ///增加一个批号数据
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool AddBatchSetting(DsBatchSetting model)
        {
            if (server.ExistBatchSetting(model.ScheduleID))
            {
                return server.UpdateBatchSetting(model);
            }
            else
            {
                return server.AddBatchSetting(model);
            }
        }
        ///<summary>
        ///更新一个批号数据
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool UpdateBatchSetting(DsBatchSetting model)
        {
            try
            {
                return server.UpdateBatchSetting(model);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        ///<summary>
        ///处方配置数据
        ///</summary>
        ///<returns></returns>
        public List<DsBatchSetting> GetDsBatchSettingDatas()
        {
            try
            {
                return server.GetBatchSettingDatas();
            }
            catch (Exception)
            {
                throw;
            }
        }
        ///<summary>
        ///从处方中获取批号数据
        ///</summary>
        ///<returns></returns>
        public List<DsBatchSetting> GetDsBatchSettingByDescDatas()
        {
            try
            {
                return server.GetPrecBatchSettingDatas();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        ///<summary>
        ///删除一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool DeleteDsBatchSetting(DsBatchSetting model)
        {
            try
            {
                return server.DeteleBatchSetting(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
