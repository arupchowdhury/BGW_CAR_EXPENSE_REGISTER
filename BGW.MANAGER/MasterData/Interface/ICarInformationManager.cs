using BGW.CAREXPENSE.MODEL.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.MasterData.Interface
{
    public interface ICarInformationManager
    {        
        void InsertCar(CarsInformationModel carsInformation);
        void UpdateCar(CarsInformationModel carsInformation);
        void DeleteCar(Int64? carCode);
    }
}
