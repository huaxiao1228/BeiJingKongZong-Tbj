using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsDrawerServer : IMsDrawer
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 根据机器Id获取药盒信息
        /// 此函数返回集合List 和字典Dictionary
        /// 因为为引用类型所以里面存储了共同的对象，
        /// 更改一个值，另一个也会改变
        /// </summary>
        /// <param name="machineid">机器Id</param>
        /// <param name="dicDgDrawer">由于是引用类型，所以需要此属性为Out</param>
        /// <returns></returns>
        public List<MsDrawer> GetDrawerByMachineId(string machineid, Dictionary<string, MsDrawer> dicDgDrawer)
        {
             
            List<MsDrawer> listMsDrawer = new List<MsDrawer>();
            try
            {
                return server.GetDrawerByMachineId(machineid, dicDgDrawer);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listMsDrawer;
        }





        /// <summary>
        /// 修改药盒信息;
        /// 特指上架或者下架
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateMsDrawer(MsDrawer drawer)
        {
            try
            {
                return server.UpdateMsDrawer(drawer);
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
        public Boolean UpdateDrawerQuantity(MsDrawer drawer)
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
        /// 获取电子标签，更新电子标签
        /// Qty
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateDrawerElectricID(MsDrawer drawer)
        {
           
            try
            {
                return server.UpdateDrawerElectricID(drawer);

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
        public List<MsDrawer> GetMsDrawerGrupByDrugId(string machineId)
        {
          
            try
            {
                return server.GetMsDrawerGrupByDrugId(machineId);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            
        }
    }
}
