using Hnbc.DSMain.GroupModel;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using System.Collections.Generic;
using System.Linq;
namespace Hnbc.DSMain.ViewsHandle
{
    //点击搜索以后，进行数据处理
    public static class Search
    {
        public static List<MenstruumGroup> GetMenstruumGroup(List<DsPrescriptionDetail> _currentPrescriptionDetail)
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
                    return GetGroupByScheduleIdThenByMenstruum(_currentPrescriptionDetail);
                case HospitalType.XiaoGan:
                    return GetGroupByMenstruumThenByScheduleId(_currentPrescriptionDetail);
                default:
                    return new List<MenstruumGroup>();
            }
        }
        //先按照批次排序，再按照溶媒排序
        static List<MenstruumGroup> GetGroupByScheduleIdThenByMenstruum(List<DsPrescriptionDetail> _currentPrescriptionDetail)
        {
            List<MenstruumGroup> CurrentMenstruumGroup = new List<MenstruumGroup>();
            CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            {
                MenstruumDrugName = string.IsNullOrEmpty(x.First().ProducerName) ? x.First().DrugName : x.First().DrugName + "(" + x.First().ProducerName + ")",

                MenstruumDrugId = x.First().DrugID,
                MenstruumDrugSpec = x.First().DrugSpec,
                TotalCountQty = x.Count(),
                BatchColor = x.First().BatchColor,
                ScheduleName = x.First().ScheduleName,
                ScheduleId = x.First().ScheduleID,
                MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
                CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为0
            }).OrderBy(t => t.Pharmacology).ThenBy(t => t.TotalCountQty).ToList();//一个批次一个批次的贴标

            //CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            //{
            //    MenstruumDrugName = x.First().DrugName,
            //    MenstruumDrugId = x.First().DrugID,
            //    MenstruumDrugSpec = x.First().DrugSpec,
            //    TotalCountQty = x.Count(),
            //    BatchColor = x.First().BatchColor,
            //    ScheduleName = x.First().ScheduleName,
            //    ScheduleId = x.First().ScheduleID,
            //    MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
            //    CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为0
            //}).OrderBy(t => t.TotalCountQty).ToList();//一个批次一个批次的贴标

            //CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.Pharmacology)).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            //{
            //    MenstruumDrugName = x.First().DrugName,
            //    MenstruumDrugId = x.First().DrugID,
            //    MenstruumDrugSpec = x.First().DrugSpec,
            //    TotalCountQty = x.Count(),
            //    BatchColor = x.First().BatchColor,
            //    ScheduleName = x.First().ScheduleName,
            //    ScheduleId = x.First().ScheduleID,
            //    Pharmacology = x.First().Pharmacology,
            //    MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
            //    CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为0
            //}).OrderBy(t => t.Pharmacology).ThenBy(t => t.TotalCountQty).ToList();//一个批次一个批次的贴标
            return CurrentMenstruumGroup;
        }
        //先按照溶媒排序，再按照批次排序
        static List<MenstruumGroup> GetGroupByMenstruumThenByScheduleId(List<DsPrescriptionDetail> _currentPrescriptionDetail)
        {
            List<MenstruumGroup> CurrentMenstruumGroup = new List<MenstruumGroup>();
            CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            {
                MenstruumDrugName = string.IsNullOrEmpty(x.First().ProducerName) ? x.First().DrugName : x.First().DrugName + "(" + x.First().ProducerName + ")",
                // MenstruumDrugName = x.First().DrugName,
                MenstruumDrugId = x.First().DrugID,
                MenstruumDrugSpec = x.First().DrugSpec,
                TotalCountQty = x.Count(),
                BatchColor = x.First().BatchColor,
                ScheduleName = x.First().ScheduleName,
                ScheduleId = x.First().ScheduleID,
                MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
                CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为0
            }).OrderBy(t => t.TotalCountQty).ToList();//一种溶媒一种溶媒的贴标

            //CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            //{
            //    MenstruumDrugName = x.First().DrugName,
            //    MenstruumDrugId = x.First().DrugID,
            //    MenstruumDrugSpec = x.First().DrugSpec,
            //    TotalCountQty = x.Count(),
            //    BatchColor = x.First().BatchColor,
            //    ScheduleName = x.First().ScheduleName,
            //    ScheduleId = x.First().ScheduleID,
            //    MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
            //    CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为0
            //}).OrderBy(t => t.TotalCountQty).ToList();//一种溶媒一种溶媒的贴标
            return CurrentMenstruumGroup;
        }
    }
}
