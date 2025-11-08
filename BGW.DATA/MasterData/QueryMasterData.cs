using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.MasterData
{
    class QueryMasterData
    {
        internal static string Qr_Car_User_List()
        {
            return $"SELECT UserCode,CUserName,Designation,T1.Designatin DesignationName,T2.Division FROM MasterData.CarsUser T0," +
                        $"Configs.tblDesignation T1,Configs.tblDivision T2 " +
                        $"WHERE T0.Designation = T1.Code AND T0.Division = T2.DCode";
        }
        internal static string Qr_Car_List()
        {
            return $"SELECT T0.*,T1.CUserName FROM MasterData.CarsInformation T0,MasterData.CarsUser T1 " +
                $"WHERE T0.RefCUserCode = T1.UserCode";
        }
        internal static string Qr_Car_Obj(Int64 carCode)
        {
            return $"SELECT T0.*,T1.CUserName FROM MasterData.CarsInformation T0,MasterData.CarsUser T1 " +
                $"WHERE T0.RefCUserCode = T1.UserCode AND T0.CarCode={carCode}";
        }
        internal static string Qr_cbo_Car_List()
        {
            return "SELECT UserCode,CUserName FROM MasterData.CarsUser";
        }
        internal static string Qr_Depriciation_List()
        {
            return $"SELECT T0.DepId,T1.CarName,T0.BaseValue,T0.DeductionRate,T2.UnitName,T0.DeductVal FROM MasterData.Depriciation T0," +
                $"MasterData.CarsInformation T1,Configs.DepUnits T2 WHERE T0.CarCode=T1.CarCode AND T0.DeductUnit=T2.UnitID";
        }
        //internal static string Qr_Depreciation_Master_Obj(Int64 carcode)
        //{
        //    return $"SELECT DepId,CarCode,BaseValue,DeductionRate,DeductUnit FROM MasterData.Depriciation WHERE CarCode={carcode}";
        //}

    }
}
