using BGW.CAREXPENSE.DATA.Securities;
using BGW.CAREXPENSE.MANAGER.Configurations.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Configurations.Interface;
using BGW.CAREXPENSE.MANAGER.Reports.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Reports.Interface;
using BGW.CAREXPENSE.MANAGER.Securities.ImplementedClass;
using BGW.CAREXPENSE.MANAGER.Securities.Interface;
using BGW.CAREXPENSE.MODEL.Configurations;
using BGW.CAREXPENSE.MODEL.Reports;
using BGW.CAREXPENSE.MODEL.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BGW.CAR_EXPENSE.WEB.SystemData
{
    public class SystemDataClass 
    {
        private readonly IUsersManager _isuers;
        private readonly IReportSystemManager _irptsystem;
        private readonly IReportParmTypeManager _irptParmType;
        private readonly IDepUnitManager _idepUnit;
        private readonly IEntryTypeManager _ientryType;
        private readonly IModulesManager _imoules;
        private readonly IMenusManager _imenus;
        private readonly ISignetureTableManager _isigneturetab;
        private readonly IUserRollManager _iuserroll;
        private readonly IJournalTypeManager _ijType;
        public SystemDataClass()
        {
            this._isuers = (IUsersManager)new UsersManager();
            this._irptsystem = new ReportSystemManager();
            this._irptParmType = new ReportParmTypeManager();
            this._idepUnit = new DepUnitManager();
            this._ientryType = new EntryTypeManager();
            _imenus = (IMenusManager)new MenuConfigManager();
            _imoules = (IModulesManager)new MenuConfigManager();
            _isigneturetab = new SignetureTableManager();
            _iuserroll = (IUserRollManager)new UsersManager();
            this._ijType = new JournalTypeManager();
        } 
        
        internal void InitializeUserRoll()
        {
            try
            {
                var rolls = new List<UserRollModel> { 
                    new UserRollModel{RollId=1,RollName="admin" },
                    new UserRollModel{RollId=2,RollName="user"}
                };
                _iuserroll.InsertRollData(rolls);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        internal void InitializeAdminUser()
        {
            try
            {
                UsersModel model = new UsersModel
                {
                    UserCode = 1,
                    FullName = "Administrator",
                    UserName = "admin",
                    Password = "admin",
                    ConfirmPassword = "admin",
                    RefRollId = 1,
                    AddedBy=1,
                    AddedDate=DateTime.Now,
                    ModifiedBy=1,
                    ModifiedDate=DateTime.Now
                };
                var userobj = new UsersData().CheckAdminUser(1);
                if (userobj)
                {                    
                    _isuers.InsertUser(model);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        internal void InitializeReportModule()
        {
            try
            {
                List<ReportsModuleModel> rptMods = new List<ReportsModuleModel>
                {
                    new ReportsModuleModel{ModuleID=1,ModuleName="MasterData",DisplayName="Master Data",IsVisible=true,EntryType="systeminput"},
                    new ReportsModuleModel{ModuleID=2,ModuleName="Transaction",DisplayName="Transaction Data",IsVisible=true,EntryType="systeminput"}
                };
                _irptsystem.Sys_Insert_Report_Module(rptMods);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void InitializeReportMenu()
        {
            try
            {
                List<ReportsMenuModel> rptMenus = new List<ReportsMenuModel>
                {
                    new ReportsMenuModel{ReportID=1,ModuleID=1,ParentID=1,MenuName="Cars",DisplayName="Cars",IsParent=true,IsVisible=true},
                    new ReportsMenuModel{ReportID=2,ModuleID=2,ParentID=2,MenuName="Expenses",DisplayName="Expenses",IsParent=true,IsVisible=true},
                    new ReportsMenuModel{ReportID=3,ModuleID=2,ParentID=3,MenuName="Fuel",DisplayName="Fuel",IsParent=true,IsVisible=true},
                    new ReportsMenuModel{ReportID=4,ModuleID=2,ParentID=4,MenuName="Mileage",DisplayName="Mileage",IsParent=true,IsVisible=true}
                };
                _irptsystem.Sys_Insert_Report_Menu(rptMenus);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        internal void InitializeRptParmType()
        {
            try
            {
                List<ReportParmTypeModel> rptParmTypes = new List<ReportParmTypeModel>
                {
                    new ReportParmTypeModel{ParmTypeId=1,ParmTypeName="text",EntryType="systeminput"},
                    new ReportParmTypeModel{ParmTypeId=2,ParmTypeName="date",EntryType="systeminput"},
                    new ReportParmTypeModel{ParmTypeId=3,ParmTypeName="query",EntryType="systeminput"},
                    new ReportParmTypeModel{ParmTypeId=4,ParmTypeName="bolean",EntryType="systeminput"}
                };
                _irptParmType.InsertRptParmType(rptParmTypes);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void InitializeDepUnit()
        {
            try
            {
                List<DepUnitsModel> depUnits = new List<DepUnitsModel>
                {
                    new DepUnitsModel{UnitID=1,UnitName="Daily",UnitVal=365},
                    new DepUnitsModel{UnitID=2,UnitName="Monthly",UnitVal=12},
                    new DepUnitsModel{UnitID=3,UnitName="Yearly",UnitVal=1}
                };
                _idepUnit.InsertDepUnit(depUnits);
            }
            catch (Exception ex)
            {
                throw ex; 
            }
        }
        internal void InitializeEntryType()
        {
            try
            {
                List<EntryTypeModel> etype = new List<EntryTypeModel>
                {
                    new EntryTypeModel{EntryTypeId=1,EntryType="systementry",Lock=true},
                    new EntryTypeModel{EntryTypeId=2,EntryType="auto",Lock=false},
                    new EntryTypeModel{EntryTypeId=3,EntryType="manual",Lock=false}
                };
                _ientryType.Inert_EntryType_System(etype);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void InitializeModule()
        {
            try
            {
                List<ModulesModel> modules = new List<ModulesModel>
                {
                    new ModulesModel{ModuleCode=1,ModuleName="Administration",DisplayName="Administration",Icon="fa-cog",Visibility=true},
                    new ModulesModel{ModuleCode=2,ModuleName="MasterData",DisplayName="Master Data",Icon="fa-users",Visibility=true},
                    new ModulesModel{ModuleCode=3,ModuleName="Transaction",DisplayName="Transaction",Icon="fa-database",Visibility=true},
                    new ModulesModel{ModuleCode=4,ModuleName="Reports",DisplayName="Reports",Icon="fa-file",Visibility=true}
                };
                _imoules.UpdateModules(modules: modules);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        internal void InitializeMenus()
        {
            try
            {
                List<MenusModel> menus = new List<MenusModel>
                {                    
                    new MenusModel{MenuCode=1,RefModuleCone=1,ParentCode=1,MenuName="Securities",DisplayName="Securities",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=2,RefModuleCone=1,ParentCode=1,MenuName="Users",DisplayName="Users",Action="UserList",
                        Controller="Users",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=3,RefModuleCone=1,ParentCode=1,MenuName="InsertUser",DisplayName="Insert",Action="InsertUser",
                        Controller="Users",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=4,RefModuleCone=1,ParentCode=1,MenuName="UpdateUser",DisplayName="Update",Action="UpdateUser",
                        Controller="Users",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=5,RefModuleCone=1,ParentCode=1,MenuName="DeleteUser",DisplayName="Delete",Action="DeleteUser",
                        Controller="Users",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=6,RefModuleCone=1,ParentCode=1,MenuName="Permission",DisplayName="Permission",Action="UserList",
                        Controller="Permission",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=7,RefModuleCone=1,ParentCode=1,MenuName="IsertPermission",DisplayName="Set Permission",Action="InsertPermission",
                        Controller="Permission",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=8,RefModuleCone=1,ParentCode=8,MenuName="Expense",DisplayName="Expense",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=9,RefModuleCone=1,ParentCode=8,MenuName="ExpenseCategory",DisplayName="Expense Category List",Action="ExCategory",
                        Controller="ExpenseCTSettings",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=10,RefModuleCone=1,ParentCode=8,MenuName="InsertCategory",DisplayName="Insert Category",Action="InsertCT",
                        Controller="ExpenseCTSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=11,RefModuleCone=1,ParentCode=8,MenuName="UpdateCategory",DisplayName="Update Category",Action="UpdateCT",
                        Controller="ExpenseCTSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=12,RefModuleCone=1,ParentCode=8,MenuName="DeleteCategory",DisplayName="Delete Category",Action="DeleteCT",
                        Controller="ExpenseCTSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=13,RefModuleCone=1,ParentCode=8,MenuName="ExpenseHead",DisplayName="Expense Head List",Action="ExHeads",
                        Controller="ExpenseHead",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=14,RefModuleCone=1,ParentCode=8,MenuName="InsertHead",DisplayName="Insert Expense Heade",Action="InsertHead",
                        Controller="ExpenseHead",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=15,RefModuleCone=1,ParentCode=8,MenuName="UpdateHead",DisplayName="Updat Expense Heade",Action="UpdateHead",
                        Controller="ExpenseHead",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=16,RefModuleCone=1,ParentCode=8,MenuName="DeleteHead",DisplayName="Delete Expense Head",Action="DeleteHead",
                        Controller="ExpenseHead",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=17,RefModuleCone=2,ParentCode=17,MenuName="Cars",DisplayName="Car List",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=18,RefModuleCone=2,ParentCode=17,MenuName="CarUsers",DisplayName="Car User List",Action="CrUsers",
                        Controller="CarUsers",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=19,RefModuleCone=2,ParentCode=17,MenuName="InsertCarUser",DisplayName="Insert User",Action="InsertCrUser",
                        Controller="CarUsers",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=20,RefModuleCone=2,ParentCode=17,MenuName="UpdateCarUser",DisplayName="Update User",Action="UpdateCrUser",
                        Controller="CarUsers",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=21,RefModuleCone=2,ParentCode=17,MenuName="DeleteCarUser",DisplayName="Delete User",Action="DeleteCrUser",
                        Controller="CarUsers",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=22,RefModuleCone=2,ParentCode=17,MenuName="CarList",DisplayName="Car List",Action="CarList",
                        Controller="CarInformation",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=23,RefModuleCone=2,ParentCode=17,MenuName="InsertCar",DisplayName="Insert Car",Action="InsertCr",
                        Controller="CarInformation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=24,RefModuleCone=2,ParentCode=17,MenuName="UpdateCar",DisplayName="Update Car",Action="UpdateCr",
                        Controller="CarInformation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=25,RefModuleCone=2,ParentCode=17,MenuName="DeleteCar",DisplayName="Delete Car",Action="DeleteCr",
                        Controller="CarInformation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=26,RefModuleCone=3,ParentCode=26,MenuName="Expenses",DisplayName="Expenses",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=27,RefModuleCone=3,ParentCode=26,MenuName="ExpenseEntry",DisplayName="Expense Entry",Action="ExpenseList",
                        Controller="ExpenseEntry",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=28,RefModuleCone=3,ParentCode=26,MenuName="InsertEx",DisplayName="Insert",Action="InsertEx",
                        Controller="ExpenseEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=29,RefModuleCone=3,ParentCode=26,MenuName="UpdateEx",DisplayName="Update",Action="UpdateEx",
                        Controller="ExpenseEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=30,RefModuleCone=3,ParentCode=26,MenuName="DeleteEx",DisplayName="Delete",Action="DeleteEx",
                        Controller="ExpenseEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=31,RefModuleCone=1,ParentCode=31,MenuName="General",DisplayName="General",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=32,RefModuleCone=1,ParentCode=31,MenuName="Periods",DisplayName="Periods",Action="Period",
                        Controller="PeriodSettings",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=33,RefModuleCone=1,ParentCode=31,MenuName="InsertPeriod",DisplayName="Insert",Action="InsertPeriod",
                        Controller="PeriodSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=34,RefModuleCone=1,ParentCode=31,MenuName="UpdatePeriod",DisplayName="Update",Action="UpdatePeriod",
                        Controller="PeriodSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=35,RefModuleCone=1,ParentCode=31,MenuName="DeletePeriod",DisplayName="Delete",Action="DeletePeriod",
                        Controller="PeriodSettings",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=36,RefModuleCone=3,ParentCode=36,MenuName="Mileage",DisplayName="Mileage",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                      new MenusModel{MenuCode=37,RefModuleCone=3,ParentCode=36,MenuName="MileageEntry",DisplayName="Mileage Entry",Action="MileageList",
                        Controller="MileageEntry",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=38,RefModuleCone=3,ParentCode=36,MenuName="InsertMileage",DisplayName="Insert",Action="InsertMileage",
                        Controller="MileageEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=39,RefModuleCone=3,ParentCode=36,MenuName="UpdateMileage",DisplayName="Update",Action="UpdateMileage",
                        Controller="MileageEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=40,RefModuleCone=3,ParentCode=36,MenuName="DeleteMileage",DisplayName="Delete",Action="DeleteMileage",
                        Controller="MileageEntry",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=41,RefModuleCone=3,ParentCode=41,MenuName="FuelConsuption",DisplayName="FuelConsuption",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=42,RefModuleCone=3,ParentCode=41,MenuName="Consumptions",DisplayName="Fuel Refill",Action="FCList",
                        Controller="FuelConsumption",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=43,RefModuleCone=3,ParentCode=41,MenuName="InsertConsumption",DisplayName="Insert",Action="InsertFC",
                        Controller="FuelConsumption",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=44,RefModuleCone=3,ParentCode=41,MenuName="UpdateConsumption",DisplayName="Update",Action="UpdateFC",
                        Controller="FuelConsumption",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=45,RefModuleCone=3,ParentCode=41,MenuName="DeleteConsuption",DisplayName="Delete",Action="DeleteFC",
                        Controller="FuelConsumption",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=46,RefModuleCone=4,ParentCode=46,MenuName="Reports",DisplayName="Reports",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=47,RefModuleCone=4,ParentCode=46,MenuName="ReportList",DisplayName="Report List",Action="ReportList",
                        Controller="Reports",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=48,RefModuleCone=4,ParentCode=46,MenuName="InsertReport",DisplayName="Insert",Action="InsertReport",
                        Controller="Reports",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=49,RefModuleCone=4,ParentCode=46,MenuName="UpdateReport",DisplayName="Update",Action="UpdateReport",
                        Controller="Reports",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=50,RefModuleCone=4,ParentCode=46,MenuName="DeleteReport",DisplayName="Delete",Action="DeleteReport",
                        Controller="Reports",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=51,RefModuleCone=4,ParentCode=51,MenuName="ViewReport",DisplayName="View Report",Action="ReportView",
                        Controller="ViewReport",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=52,RefModuleCone=2,ParentCode=52,MenuName="Depriciation",DisplayName="Depriciation",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=53,RefModuleCone=2,ParentCode=52,MenuName="DepriciationList",DisplayName="Depreciations",Action="DepriciationList",
                        Controller="Depriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=54,RefModuleCone=2,ParentCode=52,MenuName="InsertDepriciation",DisplayName="Insert",Action="InsertDepriciation",
                        Controller="Depriciation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=55,RefModuleCone=2,ParentCode=52,MenuName="UpdateDepriciation",DisplayName="Update",Action="UpdateDepriciation",
                        Controller="Depriciation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=56,RefModuleCone=2,ParentCode=52,MenuName="DeleteDepriciation",DisplayName="Delete",Action="DeleteDepriciation",
                        Controller="Depriciation",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=57,RefModuleCone=3,ParentCode=57,MenuName="DepriciationRun",DisplayName="Depriciation",Action=null,
                        Controller=null,Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=58,RefModuleCone=3,ParentCode=57,MenuName="YearlyDepreciations",DisplayName="YearlyDepreciations",Action="YearlyDepList",
                        Controller="YearlyDepriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=59,RefModuleCone=3,ParentCode=57,MenuName="RunYearlyDep",DisplayName="Run_Yearly_Dep.",Action="RunYearDep",
                        Controller="YearlyDepriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},

                     new MenusModel{MenuCode=60,RefModuleCone=3,ParentCode=26,MenuName="YearlyExpense",DisplayName="Yearly_Expenses",Action="YearlyExList",
                        Controller="YearlyExpense",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=61,RefModuleCone=3,ParentCode=26,MenuName="InsertYearlyEx",DisplayName="Insert",Action="InsertYearlyEx",
                        Controller="YearlyExpense",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=62,RefModuleCone=3,ParentCode=26,MenuName="UpdateYearlyEx",DisplayName="Update",Action="UpdateYearlyEx",
                        Controller="YearlyExpense",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=63,RefModuleCone=3,ParentCode=26,MenuName="DeleteYearlyEx",DisplayName="Delete",Action="DeleteYearlyEx",
                        Controller="YearlyExpense",Visibility=false,RouteName=null,Icon=null,InActive=false},

                     new MenusModel{MenuCode=64,RefModuleCone=3,ParentCode=41,MenuName="FuelClosingEntry",DisplayName="Fuel Closing Entry",Action="FuelClosingEntry",
                        Controller="FuelClosing",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=65,RefModuleCone=3,ParentCode=41,MenuName="InsertFuleClosing",DisplayName="Fuel Closing (Insert)",Action="FCEInsert",
                        Controller="FuelClosing",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=66,RefModuleCone=3,ParentCode=41,MenuName="UpdateFuelClosing",DisplayName="Fuel Closing (Update)",Action="FCEUpdate",
                        Controller="FuelClosing",Visibility=false,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=67,RefModuleCone=3,ParentCode=41,MenuName="DeleteFuelClosing",DisplayName="Fuel Closing (Delete)",Action="FCEDel",
                        Controller="FuelClosing",Visibility=false,RouteName=null,Icon=null,InActive=false},


                     new MenusModel{MenuCode=68,RefModuleCone=3,ParentCode=57,MenuName="YearlyDepreciations",DisplayName="YearlyDepreciations",Action="InsertManualYearDep",
                        Controller="YearlyDepriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=69,RefModuleCone=3,ParentCode=57,MenuName="YearlyDepreciations",DisplayName="YearlyDepreciations",Action="UpdateManualYearDep",
                        Controller="YearlyDepriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},
                     new MenusModel{MenuCode=70,RefModuleCone=3,ParentCode=57,MenuName="YearlyDepreciations",DisplayName="YearlyDepreciations",Action="DeleteManualYearDep",
                        Controller="YearlyDepriciation",Visibility=true,RouteName=null,Icon=null,InActive=false},

                };
                _imenus.UpdateMenus(menus:menus);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void InitialzeSignetureTable()
        {
            try
            {
                var signetures = new List<SignetureTableModel> { 
                    new SignetureTableModel{SignetureID=1,TabName="Users",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=2,TabName="Permission",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=3,TabName="ExCT",PrefixID=103,LastNumber=0},
                    new SignetureTableModel{SignetureID=4,TabName="ExHead",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=5,TabName="CarUser",PrefixID=105,LastNumber=0},
                    new SignetureTableModel{SignetureID=6,TabName="Cars",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=7,TabName="Period",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=8,TabName="Expense",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=9,TabName="Expense1",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=10,TabName="Mileage",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=11,TabName="Fuel",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=12,TabName="ReportMenu",PrefixID=112,LastNumber=0},
                    new SignetureTableModel{SignetureID=13,TabName="ReportParm",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=14,TabName="Depriciation",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=15,TabName="YearlyDep",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=16,TabName="MontlyDep",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=17,TabName="YearlyEx",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=18,TabName="YearlyEx1",PrefixID=null,LastNumber=0},
                    new SignetureTableModel{SignetureID=19,TabName="YearlyEx2",PrefixID=null,LastNumber=0},
                };
                _isigneturetab.UpdateSignetureTable(signetures);
            }
            catch (Exception ex)
            {                
                throw ex;
            }
        }
        internal void InitializeJournalType()
        {
            try
            {
                var jtypes = new List<JournalTypeModel> 
                {
                    new JournalTypeModel{JtypeCode=1,JtypeName="Cash",AddedBy=1,AddedDate=DateTime.Now},
                    new JournalTypeModel{JtypeCode=2,JtypeName="Bank",AddedBy=1,AddedDate=DateTime.Now},
                    new JournalTypeModel{JtypeCode=3,JtypeName="Default",AddedBy=1,AddedDate=DateTime.Now},
                };
                _ijType.System_Initialize_JournalType(jtypes);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}