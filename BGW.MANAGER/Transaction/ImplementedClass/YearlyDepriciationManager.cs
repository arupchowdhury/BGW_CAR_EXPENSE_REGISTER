using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.Transaction.Interface;
using BGW.CAREXPENSE.MODEL.Transaction;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Transaction.ImplementedClass
{
    public class YearlyDepriciationManager : IYearlyDepriciationManager
    {
        public void DeleteManualDep(long ydepId)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var ydepobj = new YearlyDepriciationData().YeralyDepObj(ydepId: ydepId.ToString());
                    if (ydepobj == null)
                    {
                        throw new Exception("This record does noe exist in database.");
                    }
                    if (ydepobj.EntryType == 2)
                    {
                        throw new Exception("This record has been generated from auto process. So, you cannot delete this record.");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(ydepobj, $"YdepId={ydepId}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertManualDep(YearlyDepriciationModel yearlyDepriciation)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    yearlyDepriciation.YdepId = _getWay.PrimaryKey("YearlyDep").Int64Ext();
                    yearlyDepriciation.EntryType = 3;
                    _getWay.SaveObject(yearlyDepriciation);
                    var model = yearlyDepriciation;
                    var res = _getWay.ScalerValue($"[System_Procedure].[Monthly_depreciation_process] " +
                            $"{model.YdepId},{model.CarCode},{model.CurrDep},'{model.PostingDate.ToString(StaticInfo.DBDateFormat)}',{model.EntryType},{model.AddedBy}," +
                            $"'{model.AddedDate.ToString(StaticInfo.DBDateFormat)}',{model.AddedBy},'{model.AddedDate.ToString(StaticInfo.DBDateFormat)}'");
                    if (res.ToString() != "0")
                    {
                        throw new Exception("Monthly Depreciation precessing error");
                    }

                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateManualDep(YearlyDepriciationModel yearlyDepriciation)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var ydepobj = new YearlyDepriciationData().YeralyDepObj(ydepId: yearlyDepriciation.YdepId.ToString());
                    if (ydepobj == null)
                    {
                        throw new Exception("This record does noe exist in database.");
                    }
                    if (ydepobj.EntryType == 2)
                    {
                        throw new Exception("This record has been generated from auto process. So, you cannot update this record.");
                    }
                    yearlyDepriciation.AddedBy = ydepobj.AddedBy;
                    yearlyDepriciation.AddedDate = ydepobj.AddedDate;
                    yearlyDepriciation.EntryType = ydepobj.EntryType;
                    _getWay.BeginTran();                  

                    _getWay.UpdateObject(yearlyDepriciation,$"YdepId={yearlyDepriciation.YdepId}");

                    var model = yearlyDepriciation;
                    var res = _getWay.ScalerValue($"[System_Procedure].[Monthly_depreciation_process] " +
                            $"{model.YdepId},{model.CarCode},{model.CurrDep},'{model.PostingDate.ToString(StaticInfo.DBDateFormat)}',{model.EntryType},{model.AddedBy}," +
                            $"'{model.AddedDate.ToString(StaticInfo.DBDateFormat)}',{model.ModifiedBy},'{model.ModifiedDate.ToString(StaticInfo.DBDateFormat)}'");
                    if (res.ToString() != "0")
                    {
                        throw new Exception("Monthly Depreciation precessing error");
                    }
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateYearlyDepriciation(List<YearlyDepriciationModel> yearlyDepriciations, Int64 usercode)
        {
            using(var _getWay = new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    foreach(var model in yearlyDepriciations)
                    {
                        YearlyDepriciationModel depobj = null;
                        depobj = _getWay.SingleObject(new YearlyDepriciationModel(), 
                            $" PostingDate='{model.PostingDate.ToString(StaticInfo.DBDateFormat)}' AND PeriodCode='{model.PeriodCode}' AND CarCode={model.CarCode}");
                        if (depobj == null)
                        {
                            model.AddedBy = usercode;
                            model.AddedDate = DateTime.Now;
                            model.ModifiedBy = usercode;
                            model.ModifiedDate = DateTime.Now;
                            model.YdepId = _getWay.PrimaryKey("YearlyDep").Int64Ext();
                            model.EntryType = 2;
                            
                            _getWay.SaveObject(model);
                        }
                        else if (depobj.EntryType == 3)
                        {
                            continue;
                        }
                        else
                        {
                            model.YdepId = depobj.YdepId;
                            model.AddedBy = depobj.AddedBy;
                            model.AddedDate = depobj.AddedDate;
                            model.ModifiedBy = usercode;
                            model.ModifiedDate = DateTime.Now;
                            model.EntryType = 2;
                            _getWay.UpdateObject(model,$" YdepId= {model.YdepId}");
                        }
                        var res = _getWay.ScalerValue($"[System_Procedure].[Monthly_depreciation_process] " +
                            $"{model.YdepId},{model.CarCode},{model.CurrDep},'{model.PostingDate.ToString(StaticInfo.DBDateFormat)}',{model.EntryType},{model.AddedBy}," +
                            $"'{model.AddedDate.ToString(StaticInfo.DBDateFormat)}',{model.ModifiedBy},'{model.ModifiedDate.ToString(StaticInfo.DBDateFormat)}'");
                        if (res.ToString() != "0")
                        {
                            throw new Exception("Monthly Depreciation precessing error");
                        }
                        
                    }
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }
    }
}
