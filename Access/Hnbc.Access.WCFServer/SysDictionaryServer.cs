using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Access.IServer;
using Hnbc.Access.WCFClientServer.WorkStationService;
using Hnbc.Models;
using System.Data;

namespace Hnbc.Access.WCFClientServer
{
    /// <summary>
    /// 数据访问类:sys_dictionary
    /// </summary>
    public partial class SysDictionaryServer : ISysDictionary
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysDictionaryServer()
        { }
        #region  BasicMethod
        public bool ExistsSysDictionary(string DictionaryID)
        {
            return wsc.ExistsSysDictionary(DictionaryID);
        }

        public bool AddSysDictionary(SysDictionary model)
        {
            return wsc.AddSysDictionary(model);
        }

        public bool UpdateSysDictionary(SysDictionary model)
        {
            return wsc.UpdateSysDictionary(model);
        }

        public bool DeleteSysDictionary(string DictionaryID)
        {
            return wsc.DeleteSysDictionary(DictionaryID);
        }

        public bool DeleteSysDictionaryList(string DictionaryIDlist)
        {
            return wsc.DeleteSysDictionaryList(DictionaryIDlist);
        }

        public SysDictionary GetSysDictionaryModel(string DictionaryID)
        {
            return wsc.GetSysDictionaryModelOne(DictionaryID);
         
        }

        public SysDictionary GetSysDictionaryModel(string Code, string DictionaryKey)
        {
            return wsc.GetSysDictionaryModel(Code, DictionaryKey);
        }

        public DataSet GetSysDictionaryList(string strWhere)
        {
            return wsc.GetSysDictionaryList(strWhere);
        }

        public DataSet GetSysDictionaryAndCategoryList(string strWhere)
        {
            return wsc.GetSysDictionaryAndCategoryList(strWhere);
        }

   
        public DataSet GetSysDictionaryListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysDictionaryListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysDictionaryRecordCount(string strWhere)
        {
            return wsc.GetSysDictionaryRecordCount(strWhere);
        }

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysDictionary DataRowToSysDictionaryModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

