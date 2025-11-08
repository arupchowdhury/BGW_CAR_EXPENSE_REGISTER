using BGW.CAREXPENSE.DATA.MasterData;
using BGW.CAREXPENSE.DATA.Transaction;
using BGW.CAREXPENSE.MANAGER.MasterData.Interface;
using BGW.CAREXPENSE.MODEL.MasterData;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.ImplementedClass
{
    public class CarInformationManager : ICarInformationManager
    {
        public void DeleteCar(long? carCode)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    var expenseListbyCar = new ExpenseData().ExpenseListAll().FindAll(e=>e.RefCarCode==carCode);
                    if (expenseListbyCar.Count > 0)
                    {
                        throw new Exception("This record cannot be deleted. Active transation exists for this car.");
                    }
                    var carobj = new CarInformationData().CarObj(carCode);
                    if (carobj == null)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    _getWay.BeginTran();
                    _getWay.DeleteObject(carobj, $"CarCode={carCode}");
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void InsertCar(CarsInformationModel carsInformation)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    _getWay.BeginTran();
                    carsInformation.CarCode = _getWay.PrimaryKey("Cars").Int64Ext();
                    _getWay.SaveObject(carsInformation);
                    _getWay.CommitTran();
                }
                catch (Exception ex)
                {
                    _getWay.RollBack();
                    throw ex;
                }
            }
        }

        public void UpdateCar(CarsInformationModel carsInformation)
        {
            using(var _getWay=new GetWay())
            {
                try
                {
                    if (carsInformation.CarCode == null)
                    {
                        throw new Exception("Car code is empty");
                    }
                    var carobj = new CarInformationData().CarObj(carsInformation.CarCode);
                    if (carobj == null)
                    {
                        throw new Exception("This record doesn't exists in database");
                    }
                    carsInformation.AddedBy = carobj.AddedBy;
                    carsInformation.AddedDate = carobj.AddedDate;

                    _getWay.BeginTran();
                    _getWay.UpdateObject(carsInformation, $"CarCode={carsInformation.CarCode}");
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
