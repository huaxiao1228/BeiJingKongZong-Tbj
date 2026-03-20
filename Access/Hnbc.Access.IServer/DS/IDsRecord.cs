using Hnbc.Models;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    public interface IDsRecord
    {
        //判断是否存在贴标记录
        bool ExistRecord(string recordId);
        //添加贴标记录
        bool AddRecord(DsRecord model);
        //更新贴标记录
        bool UpdateRecord(DsRecord model);
        bool UpdateIsBack(string LabelBarCode);
        /// <summary>
        /// 查询补贴记录
        /// </summary>
        /// <param name="startTime">贴标开始时间</param>
        /// <param name="endTime">贴标结束时间</param>
        /// <param name="batchNo">批次名称</param>
        /// <param name="printNum">打印序号</param>
        /// <param name="lableBarCode">条码号</param>
        /// <returns></returns>
        List<DsRecord> GetRecordByInfo(DateTime startTime, DateTime endTime, string batchName, string printNum, string lableBarCode);
    }
}
