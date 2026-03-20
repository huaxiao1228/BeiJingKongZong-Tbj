using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExDrawerBusiness : Business
    {
        public IExDrawer server = null;
        public ExDrawerBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExDrawerServer")) as IExDrawer;
        }

        /// <summary>
        /// 获取药盒
        /// </summary>
        /// <param name="machineid"></param>
        /// <param name="DicDrawer"></param>
        /// <returns></returns>
        public List<ExDrawer> GetDrawerByMachineid(string machineid, Dictionary<string, Models.ExDrawer> DicDrawer)
        {
            try
            {
                return server.GetDrawerByMachineId(machineid, DicDrawer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 修改药盒信息;
        /// 特指上架或者下架
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateExDrawer(ExDrawer drawer)
        {
            try
            {
                return server.UpdateExDrawer(drawer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 更新库存
        /// Qty
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateDrawerQuantity(ExDrawer drawer)
        {
            try
            {
                return server.UpdateDrawerQuantity(drawer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


      

           /// <summary>
        /// 统计库存
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public List<ExDrawer> GetExDrawerGrupByDrugId(string machineId)
        {
            try
            {
                return server.GetExDrawerGrupByDrugId(machineId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
 
        }
    }
}
