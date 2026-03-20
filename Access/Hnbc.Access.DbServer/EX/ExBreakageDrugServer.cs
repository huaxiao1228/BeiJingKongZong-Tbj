using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExBreakageDrugServer : IExBreakageDrug
    {
        public bool AddExBreakageDrug(ExBreakageDrug model, int breakageQty)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("  INSERT INTO zdg_breakagedrug ");
            strSql.Append("  ( BreakageId ,TakingId ,DrawerId ,DrugID ,BatchID ,Qty ,Reason ,OpTime ,OpUserI ,OpUserII) ");
            strSql.Append("   VALUES  ");
            strSql.AppendFormat("  (UUID_SHORT(),'{0}','{1}','{2}','{3}',{4},'{5}',NOW(),'{6}','{7}') ",
                model.TakingId, model.DrawerId, model.DrugID, model.BatchID, model.Qty, model.Reason,  model.OpUserI, model.OpUserII
                );



            StringBuilder strSql1 = new StringBuilder();
            strSql1.Append(" UPDATE zdg_takingdrug ");
            strSql1.Append(" SET ");
            strSql1.AppendFormat(" BreakageQty = {0} ", breakageQty);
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
