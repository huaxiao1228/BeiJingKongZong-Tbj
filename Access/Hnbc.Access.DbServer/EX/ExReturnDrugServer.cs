using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExReturnDrugServer : IExReturnDrug
    {
       /// <summary>
       /// 新增退药记录表
       /// </summary>
       /// <param name="model"></param>
       /// <returns></returns>
        public bool AddExReturnDrug(ExReturnDrug model, int returnQty)
       {
           StringBuilder strSql = new StringBuilder();
           strSql.Append("    INSERT INTO zdg_returndrug  ");
           strSql.Append("    ( ReturnId ,TakingId ,DrawerId ,DrugId ,BatchId ,Qty ,OpTime ,OpUserI ,OpUserII ,Extend1 ,Extend2 ,Extend3 ) ");
           strSql.Append("    VALUES ");
           strSql.AppendFormat("    (UUID_SHORT(),'{0}','{1}','{2}','{3}',{4},'{5}','{6}','{7}','{8}','{9}','{10}')",
            model.TakingId, model.DrawerId, model.DrugId, model.BatchId, model.Qty, model.OpTime, model.OpUserI, model.OpUserII, model.Extend1, model.Extend2, model.Extend3
               );



           StringBuilder strSql1 = new StringBuilder();
           strSql1.Append(" UPDATE zdg_takingdrug ");
           strSql1.Append(" SET ");
           strSql1.AppendFormat(" ReturnQty = {0} ", returnQty);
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
