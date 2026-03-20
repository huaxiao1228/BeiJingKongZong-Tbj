using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExRecycleDrugServer : IExRecycleDrug
    {
        /// <summary>
        /// 新增回收记录
        /// </summary>
        /// <param name="model"></param>F:\HCC\NewMS200\Access\Hnbc.Access.DbServer\MS\MsDestroyedDrugServer.cs
        /// <returns></returns>
        public bool AddExRecycleDrug(ExRecycleDrug model, int emptyQty)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("  INSERT INTO zdg_recycledrug ");
            strSql.Append(" ( RecycleId ,TakingId ,DrawerId ,DrugId ,BatchId ,Qty ,OpTime ,OpUserI ,OpUserII )  ");
            strSql.Append(" VALUES  ");
            strSql.AppendFormat(" (UUID_SHORT(),'{0}','{1}','{2}','{3}',{4},NOW(),'{5}','{6}') ",
            model.TakingId, model.DrawerId, model.DrugId, model.BatchId, model.Qty, model.OpUserI, model.OpUserII);


            //更新主表记录
            StringBuilder strSql1 = new StringBuilder();
            strSql1.Append(" UPDATE zdg_takingdrug ");
            strSql1.Append(" SET ");
            strSql1.AppendFormat(" EmptyQty = {0} ", emptyQty);
            strSql1.Append(" WHERE ");
            strSql1.AppendFormat(" TakingId = '{0}' ", model.TakingId);

            List<string> list = new List<string>();
            list.Add(strSql.ToString());
            list.Add(strSql1.ToString());

            try
            {
                int rows = DbHelperMySQL.ExecuteSqlTran(list);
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
