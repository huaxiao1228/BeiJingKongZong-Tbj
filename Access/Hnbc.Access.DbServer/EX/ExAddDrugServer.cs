using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExAddDrugServer : IExAddDrug
    {

        /// <summary>
        /// 加药记录
        /// 新增加药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExAddDrug(ExAddDrug model)
        {
            //zdg_adddrug 加药表数据
            StringBuilder strSql_addDrug = new StringBuilder();
            strSql_addDrug.Append(" INSERT INTO zdg_adddrug ( AddId ,DrawerId ,DrugId ,BatchId ,Qty ,OpTime ,OpUserI ,OpUserII ,MachineId ) ");
            strSql_addDrug.AppendFormat(" Select '{0}','{1}','{2}','{3}',{4},'{5}','{6}','{7}','{8}'  From dual ",
                                model.AddId, model.DrawerId, model.DrugId, model.BatchId, model.Qty, model.OpTime, model.OpUserI, model.OpUserII, model.MachineId);
            strSql_addDrug.AppendFormat(" Where Not exists (Select *from zdg_adddrug where AddId ='{0}') ", model.AddId);

            try
            {
                int rows = DbHelperMySQL.ExecuteSql(strSql_addDrug.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
