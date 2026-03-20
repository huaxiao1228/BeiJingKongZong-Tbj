using Hnbc.Access.IServer;
using Hnbc.Models;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    public class DsRecordBusiness : Business
    {
        IDsRecord server = null;
        public DsRecordBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("DsRecordServer")) as IDsRecord;
        }
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="recordId"></param>
        ///<returns></returns>
        public bool ExistRecord(string recordId)
        {
            return server.ExistRecord(recordId);
        }
        ///<summary>
        ///增加一条记录
        ///</summary>
        ///<param name="record"></param>
        ///<returns></returns>
        public bool  AddRecord(DsRecord record)
        {
            return server.AddRecord(record);
        }
        ///<summary>
        ///更新一条记录
        ///</summary>
        ///<param name="record"></param>
        ///<returns></returns>
        public bool UpdateRecord(DsRecord record)
        {
            return server.UpdateRecord(record);
        }
        public bool UpdateIsBack(string LabelBarCode)
        {
            return server.UpdateIsBack(LabelBarCode);
        }
        ///<summary>
        ///获取贴标记录
        ///</summary>
        ///<param name="startTime"></param>
        ///<param name="endTime"></param>
        ///<param name="patinetName"></param>
        ///<param name="batchNo"></param>
        ///<returns></returns>
        public List<DsRecord> GetRecordByInfo(DateTime startTime, DateTime endTime, string batchName, string printNum, string lableBarCode)
        {
            return server.GetRecordByInfo(startTime, endTime, batchName, printNum, lableBarCode);
        }
    }
}
