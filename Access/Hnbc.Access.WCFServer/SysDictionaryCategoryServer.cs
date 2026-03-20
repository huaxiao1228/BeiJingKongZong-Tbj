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
	/// 数据访问类:sys_dictionary_category
	/// </summary>
	public partial class SysDictionaryCategoryServer:ISysDictionaryCategory
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
		public SysDictionaryCategoryServer()
		{}
		#region  BasicMethod


        public bool ExistsSysDictionaryCategory(string CategoryID)
        {
            return wsc.ExistsSysDictionaryCategory(CategoryID);
        }

        public bool AddSysDictionaryCategory(SysDictionaryCategory model)
        {
            return wsc.AddSysDictionaryCategory(model);
        }

        public bool UpdateSysDictionaryCategory(SysDictionaryCategory model)
        {
            return wsc.UpdateSysDictionaryCategory(model);
        }

        public bool DeleteSysDictionaryCategory(string CategoryID)
        {
            return wsc.DeleteSysDictionaryCategory(CategoryID);
        }

        public bool DeleteSysDictionaryCategoryList(string CategoryIDlist)
        {
            return wsc.DeleteSysDictionaryCategoryList(CategoryIDlist);
        }

        public SysDictionaryCategory GetSysDictionaryCategoryModel(string CategoryID)
        {
            return wsc.GetSysDictionaryCategoryModel(CategoryID);
        }

        public DataSet GetSysDictionaryCategoryList(string strWhere)
        {
            return wsc.GetSysDictionaryCategoryList(strWhere);
        }



        public DataSet GetSysDictionaryCategoryListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysDictionaryCategoryListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysDictionaryCategoryRecordCount(string strWhere)
        {
            return wsc.GetSysDictionaryCategoryRecordCount(strWhere);
        }

		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysDictionaryCategory DataRowToSysDictionaryCategoryModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

