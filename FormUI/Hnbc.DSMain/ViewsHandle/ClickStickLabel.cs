using Hnbc.DSMain.Common;
using Hnbc.DSMain.GroupModel;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using System.Collections.Generic;
using System.Linq;
namespace Hnbc.DSMain.ViewsHandle
{
    //点击"自动贴标"以后进行数据处理
    public static class ClickStickLabel
    {
        //获得主药列表
        public static List<MainDrugGroupCount> GetMainDrugList(ref List<DsPrescriptionDetail> listPrescription, MenstruumGroup nowMenstruumInfo)
        {
            switch (Config.Instance.HospitalType)
            {
                case HospitalType.Default:
                case HospitalType.XuChang:
                case HospitalType.KunMinErtong:
                case HospitalType.ShunDe:
                case HospitalType.ZhuMaDian:
                case HospitalType.ZhangZhouSY:
                case HospitalType.SheYang:
                    return GetDefaultList(ref listPrescription, nowMenstruumInfo);
                case HospitalType.SuQian:
                    return GetSuQianList(ref listPrescription, nowMenstruumInfo);
                default:
                    return new List<MainDrugGroupCount>();
            }
        }
        //宿迁获取主药方式
        static List<MainDrugGroupCount> GetSuQianList(ref List<DsPrescriptionDetail> listPrescription, MenstruumGroup nowMenstruumInfo)
        {
            //该处方子信息下的所有溶媒信息
            //找出所有处方ID
            List<string> listPreId = listPrescription.Where(p => p.IsMenstruum == 0).Select(p => p.PrescriptionID).Distinct().ToList();
            foreach (string preId in listPreId)
            {
                string mainDrugName = "";
                string DrugSpec = "";
                //科室名称
                string orgnizationName = "";
                //主药名称
                if (listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).Count() > 0)
                {
                    mainDrugName = listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugName;
                    DrugSpec = listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugSpec;
                }
                //XS批次比较特别；按照科室出来;而且xs批次只有溶媒
                if (nowMenstruumInfo.ScheduleId == "XS")
                {
                    if (listPrescription.Where(p => p.IsMenstruum == 0).Where(p => p.PrescriptionID == preId).Count() > 0)
                    {
                        orgnizationName = listPrescription.Where(p => p.IsMenstruum == 0).Where(p => p.PrescriptionID == preId).FirstOrDefault().OrganizationName;
                    }
                    //科室进行赋值
                    listPrescription.Where(p => p.PrescriptionID == preId).ForEach(t => t.MainDrugName = orgnizationName);
                }
                else//主药进行赋值
                {
                    listPrescription.Where(p => p.PrescriptionID == preId).ForEach(t => t.MainDrugName = mainDrugName + DrugSpec);
                }
            }
            List<MainDrugGroupCount> mainDrugCountList = new List<MainDrugGroupCount>();
            //XS批次比较特别；按照科室出来;而且xs批次只有溶媒
            if (nowMenstruumInfo.ScheduleId == "XS")
            {
                mainDrugCountList = listPrescription.Where(p => p.IsMenstruum == 0).GroupBy(s => s.MainDrugName).Select(x => new MainDrugGroupCount
                {
                    MainDrugName = x.First().MainDrugName,
                    MenstruumCount = x.Count(),//对应溶媒总数量
                    MainDrugCount = x.Sum(z => Util.TryDouble(z.Quality.RegexReplace("\\D", ""))),//主药总数量(替换掉非数字的东西)
                }).OrderByDescending(t => t.MenstruumCount).ToList();//用药数量按照科室从大到小出来
            }  //其他批次按照药品出来
            else
            {
                mainDrugCountList = listPrescription.Where(p => p.IsMenstruum == 1).GroupBy(s => s.MainDrugName).Select(x => new MainDrugGroupCount
                {
                    MainDrugName = x.First().MainDrugName,
                    MenstruumCount = x.Count(),//对应溶媒总数量
                    MainDrugCount = x.Sum(z => Util.TryDouble(z.Quality.RegexReplace("\\D", ""))),//主药总数量(替换掉非数字的东西)
                }).OrderByDescending(t => t.MenstruumCount).ToList();//用药数量按照主药数量排序
            }
            return mainDrugCountList;
        }
        //默认方式
        static List<MainDrugGroupCount> GetDefaultList(ref List<DsPrescriptionDetail> listPrescription, MenstruumGroup nowMenstruumInfo)
        {
            //该处方子信息下的所有溶媒信息
            //找出所有处方ID
            List<string> listPreId = listPrescription.Where(p => p.IsMenstruum == 0).Select(p => p.PrescriptionID).Distinct().ToList();
            foreach (string preId in listPreId)
            {
                string mainDrugName = "";
                string DrugSpec = "";
                //主药名称
                if (listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).Count() > 0)
                {
                    mainDrugName = listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugName;
                    DrugSpec = listPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugSpec;
                }
                listPrescription.Where(p => p.PrescriptionID == preId).ForEach(t => t.MainDrugName = mainDrugName + DrugSpec);
            }
            List<MainDrugGroupCount> mainDrugCountList = new List<MainDrugGroupCount>();
            mainDrugCountList = listPrescription.Where(p => p.IsMenstruum == 1).GroupBy(s => s.DrugID).Select(x => new MainDrugGroupCount
            {
                OrganizationName = x.First().OrganizationName,
                MainDrugName = x.First().MainDrugName,
                DrugId=x.First().DrugID,
                MenstruumCount = x.Count(),//对应溶媒总数量
                MainDrugCount = x.Sum(z => Util.TryDouble(z.Quality.RegexReplace("\\D", ""))),//主药总数量(替换掉非数字的东西)
            }).OrderByDescending(t => t.MenstruumCount).ToList();//用药数量按照主药数量排序
            return mainDrugCountList;
        }
    }
}
