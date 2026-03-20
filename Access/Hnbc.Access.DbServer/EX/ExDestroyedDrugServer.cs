using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExDestroyedDrugServer : IExDestroyedDrug
    {
        /// <summary>
        /// 新增余液销毁记录
        /// </summary>
        /// <param name="model"></param>
        /// <param name="destroyeQty"></param>
        /// <returns></returns>
        public bool AddExDestroyedDrug(ExDestroyedDrug model, decimal destroyeQty)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("   INSERT INTO zdg_destroyeddrug ");
            strSql.Append(" ( DestructionId ,TakingId ,DrawerId ,DrugId ,BatchId ,Qty ,OpTime ,OpUserI ,OpUserII)  ");
            strSql.Append("  VALUES  ");
            strSql.AppendFormat("  (UUID_SHORT(),'{0}','{1}','{2}','{3}',{4},NOW(),'{5}','{6}')  ",
              model.TakingId, model.DrawerId, model.DrugId, model.BatchId, model.Qty, model.OpUserI, model.OpUserII
                );

            StringBuilder strSql1 = new StringBuilder();
            strSql1.Append(" UPDATE zdg_takingdrug ");
            strSql1.Append(" SET ");
            strSql1.AppendFormat(" DestroyedQty = {0} ", destroyeQty);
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
