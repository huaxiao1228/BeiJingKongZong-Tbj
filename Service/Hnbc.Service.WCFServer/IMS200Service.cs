using Hnbc.Access.IServer.ZDG;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;

namespace Hnbc.Service.WCFServer
{
    
    [ServiceContract]
    public interface IMS200Service 
    {
         [OperationContract]
        bool AddMsAddDrug(MsAddDrug model);
         [OperationContract]
        bool AddMsBreakageDrug(MsBreakageDrug model, int breakageQty);

         [OperationContract]
        bool AddMsDestroyedDrug(MsDestroyedDrug model, decimal destroyeQty);
        /// <summary>
        /// 根据机器Id获取药盒信息
        /// 此函数返回集合List 和字典Dictionary
        /// 因为为引用类型所以里面存储了共同的对象，
        /// 更改一个值，另一个也会改变
        /// </summary>
        /// <param name="machineid">机器Id</param>
        /// <param name="dicDgDrawer">由于是引用类型，所以需要此属性为Out</param>
        /// <returns></returns>
         [OperationContract]
        List<MsDrawer> GetDrawerByMachineId(string machineid, Dictionary<string, MsDrawer> dicDgDrawer);

        /// <summary>
        /// 修改药盒信息;
        /// 特指上架或者下架
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
         [OperationContract]
        Boolean UpdateMsDrawer(MsDrawer drawer);

        /// <summary>
        /// 更新库存
        /// Qty
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
         [OperationContract]
        Boolean UpdateDrawerQuantity(MsDrawer drawer);


        /// <summary>
        /// 获取电子标签，更新电子标签
        /// Qty
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
         [OperationContract]
        Boolean UpdateDrawerElectricID(MsDrawer drawer);

        /// <summary>
        /// 统计报表
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MsDrawer> GetMsDrawerGrupByDrugId(string machineId);

        /// <summary>
        /// 获取套餐信息
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        List<MsPackage> GetMsPackageList();
        /// <summary>
        /// 新增数套餐数据
        /// 或者修改套餐数据
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddUpDateMsPackage(MsPackage model);

        /// <summary>
        /// 删除套餐
        /// </summary>
        /// <param name="packId"></param>
        /// <returns></returns>
         [OperationContract]
        bool DeleteMsPackage(string packId);

        /// <summary>
        /// 删除子项
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="packId"></param>
        /// <returns></returns>
         [OperationContract]
        bool DeleteMsPackageDetaile(string Id);
        /// <summary>
        /// 回收记录添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddMsRecycleDrug(MsRecycleDrug model, int emptyQty);

        /// <summary>
        /// 新增退药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddMsReturnDrug(MsReturnDrug model, int returnQty);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddPreMsTakingdrug(MsTakingdrug model);
        /// <summary>
        /// 新增取药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddMsTakingdrug(MsTakingdrug model);


        /// <summary>
        /// 获取患者生成医嘱界面
        /// 选择已经取药的患者取药记录
        /// </summary>
        /// <param name="opretId">手术Id</param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingMyPatient> GetListOpretMsTakingDrug(string opretId, string machineId);


        /// <summary>
        /// 我的患者界面，获取应急取药数据
        /// </summary>
        /// <param name="beginTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="machineId">取药机器Id</param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingMyPatient> GetListOrdinaryMsTakingDrugByTime(DateTime beginTime, DateTime endTime, string machineId, string opuserId);

        /// <summary>
        /// 用法用量
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool UpdateDosageUsage(MsTakingMyPatient model);
        /// <summary>
        /// 更新记录
        /// 创建医嘱信息时，需要将其状态改为 2
        ///1、修改记录Taking表中的OpStatus状态为2，已经生成医嘱
        ///2、如果是应急取药数据，则需要将TakeType状态改为2，手术取药，且将OPID改为 该手术ID
        /// </summary>
        /// <param name="take">记录对象</param>
        /// <param name="opid">选择的手术Id</param>
        /// <returns></returns>
         [OperationContract]
        Boolean UpdateTakingCreatePrescription(List<MsTakingMyPatient> takes, string opid);


        /// <summary>
        /// 获取退药、报损取药信息
        /// </summary>
        /// <param name="machineId">机器id </param>
        /// <param name="beginTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="opuserId">取药人</param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingFourInone> GetListOpBackBreak(string machineId, DateTime beginTime, DateTime endTime, string opuserId);


        /// <summary>
        /// 获取回收层数据
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingFourInone> GetListRecycle(string machineId, DateTime beginTime, DateTime endTime, string opuserId);

        /// <summary>
        /// 余液销毁数据显示(已经生成医嘱的信息)
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingFourInone> GetListOpDrugDestroyed(string machineId, DateTime beginTime, DateTime endTime, string opuserId);


        /// <summary>
        /// 空瓶提取信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
         [OperationContract]
        List<MsTakingFourInone> GetListDrugExtract(string machineId, DateTime beginTime, DateTime endTime, string opuserId);

        /// <summary>
        /// 更新空瓶是否已经提取
        /// </summary>
        /// <param name="CurrentDatas"></param>
        /// <returns></returns>
         [OperationContract]
        bool UpDateTakingIsExtract(List<MsTakingFourInone> CurrentDatas);

        /// <summary>
        /// 获取所有的药品
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        List<MSysDrug> GetMSysDrugALL();

        /// <summary>
        /// 根据药品获取批号
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        List<MSysDrugBatch> GetMSysDrugBatchByDrugId(string drugId);

        /// <summary>
        /// 新增批号
        /// </summary>
        /// <param name="drugBatch">批号对象</param>
        /// <returns></returns>
         [OperationContract]
        bool AddMSysDrugBatch(MSysDrugBatch drugBatch);

        /// <summary>
        /// 获取已取药手术信息
        /// </summary>
        /// <param name="machineId">机器Id</param>
        /// <param name="opStatus">取药状态</param>
        /// <param name="dtBeginTime">开始时间</param>
        /// <param name="dtEndTime">结束时间</param>
        /// <returns></returns>
         [OperationContract]
        List<MSysOperation> GetMSysOperationByTime(string machineId, int opStatus, DateTime dtBeginTime, DateTime dtEndTime, string opuserId = null);

        /// <summary>
        /// 已经取药手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysOperation> GetMSysOperationAlready(string machineId, DateTime dtBeginTime, DateTime dtEndTime, string opuserId);

        /// <summary>
        /// 未取药手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysOperation> GetMSysOperationNotTaking(string machineId, DateTime dtBeginTime, DateTime dtEndTime);

        /// <summary>
        /// 根据手术Id更新取药状态，及取药人
        /// </summary>
        /// <param name="opId"></param>
        /// <param name="opStatus"></param>
         [OperationContract]
        bool UpDataMSysOperationOpStatus(string opId, int opStatus, string userId);

        /// <summary>
        /// 新增手术信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddMSysOperation(MSysOperation model);


        /// <summary>
        /// 通过模糊查询患者信息
        /// </summary>
        /// <param name="whereString"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysPatient> GetListMSysPatient(string whereString);


        /// <summary>
        /// 获取所有手术间信息，仅限于产品为2类型的，即终端小柜
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysDeviceZone> GetListMSysDeviceZoneByMaType(int machineType);

        /// <summary>
        /// 获取所有未取药处方信息
        /// </summary>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysPrescription> GetMSysPrescription(DateTime beginTime, DateTime endTime);

        /// <summary>
        /// 更新处方状态，表示已经取药
        /// </summary>
        /// <param name="proId"></param>
        /// <param name="prescriptionFinishTime"></param>
        /// <param name="opStatus"></param>
        /// <returns></returns>
         [OperationContract]
        bool UpdateMSysPrescription(string proId, DateTime prescriptionFinishTime, int opStatus);

        /// <summary>
        /// 获取所有登录用户信息。
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        List<MSysFramUser> GetSysFramUserList(string machineId);

        /// <summary>
        /// 获取菜单信息
        /// </summary>
        /// <param name="roleId">角色Id，在登录之后获取</param>
        /// <param name="machineType"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType);

        /// <summary>
        /// 通过本地配置文件的机器Id，获取产品表，得知产品类型
        /// 在登录之前获取。
        /// </summary>
        /// <param name="machineId">本地读取的机器Id</param>
        /// <returns></returns>
         [OperationContract]
        MSysMachine GetSysMachine(string machineId);

        /// <summary>
        /// 保存视频信息到数据库
        /// </summary>
        /// <param name="sysVideo"></param>
        /// <returns></returns>
         [OperationContract]
        Boolean AddSysVideo(MSysVideo sysVideo);
        /// <summary>
        /// 上传视频之后，修改文件路径
        /// </summary>
        /// <param name="sysVideo"></param>
        /// <returns></returns>
         [OperationContract]
        Boolean UpdateSysVideo(MSysVideo sysVideo);

        /// <summary>
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        MSysOrganization GetSysOrganization();

        /// <summary>
        /// 获取所有的信息科室
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        List<MSysOrganization> GetALLSysOrganization();

        /// <summary>
        /// 获取数据字典，登录的时候全部获取，当内层用
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary();

        /// <summary>
        /// 获取用指纹详细信息
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
         [OperationContract]
        MSysEmployeeDetail GetSysEmployeeDetail(string employeeId);

        /// <summary>
        /// 新增指纹
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool AddMsSysEmployeeDetail(MSysEmployeeDetail model);

        /// <summary>
        /// 更新指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
         [OperationContract]
        bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model);

        /// <summary>
        /// 获取系统配置参数
        /// </summary>
        /// <returns></returns>
         [OperationContract]
        Dictionary<string, string> GetSysConfingDictionary();

        /// <summary>
        /// 通过用户获取数据权限
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
         [OperationContract]
        List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId);
    }
}
