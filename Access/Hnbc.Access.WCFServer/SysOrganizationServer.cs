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
    /// 数据访问类:sys_organization
    /// </summary>
    public partial class SysOrganizationServer : ISysOrganization
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysOrganizationServer()
        { }
        #region  BasicMethod
        public bool ExistsSysOrganization(string OrganizationID)
        {
            return wsc.ExistsSysOrganization(OrganizationID);
        }

        public bool AddSysOrganization(SysOrganization model)
        {
            return wsc.AddSysOrganization(model);
        }

        public bool UpdateSysOrganization(SysOrganization model)
        {
            return wsc.UpdateSysOrganization(model);
        }

        public bool DeleteSysOrganization(string OrganizationID)
        {
            return wsc.DeleteSysOrganization(OrganizationID);
        }

        public bool DeleteSysOrganizationList(string OrganizationIDlist)
        {
            return wsc.ExistsSysOrganization(OrganizationIDlist);
        }

        public SysOrganization GetSysOrganizationModel(string OrganizationID)
        {
            return wsc.GetSysOrganizationModel(OrganizationID);
        }

        public DataSet GetSysOrganizationList(string strWhere)
        {
            return wsc.GetSysOrganizationList(strWhere);
        }
 

        public int GetSysOrganizationRecordCount(string strWhere)
        {
            return wsc.GetSysOrganizationRecordCount(strWhere);
        }

        public DataSet GetSysOrganizationListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysOrganizationListByPage(strWhere, orderby, startIndex, endIndex);
        }

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


         /// <summary>
        ///  获取机构及其下属机构信息
        /// </summary>
        /// <param name="OrganizationID"></param>
        /// <returns></returns>
        public DataTable GetSysOrganizationAndChildList(string OrganizationID)
        {
            return wsc.GetSysOrganizationAndChildList(OrganizationID);
        }
        public SysOrganization DataRowToSysOrganizationModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

