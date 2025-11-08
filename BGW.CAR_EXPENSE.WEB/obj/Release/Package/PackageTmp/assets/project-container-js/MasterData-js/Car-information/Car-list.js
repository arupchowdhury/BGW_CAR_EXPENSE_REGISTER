var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Car List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQCarList(JQGrid_1);

    setTimeout(function () {
        fnGridData();
    }, 100);
});
// CarCode, DisplayCode, CarName, ModelNo, RegNo, EngineNo, ChessiesNo, YearOfMenufecture, RegYear, PurchaseDate, RefCUserCode, PurchasePrice, ServiceStatus
function fnJQCarList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['Car_Code', 'Code', 'Name', 'Model', 'Reg_No', 'Engine', 'Chessies_No',
            'MF_Y', 'Reg_Year', 'Purchase_Date', 'User', 'Price','Status', '||'],
        colModel: [
            { name: 'CarCode', index: 'CarCode', key: false, width: 80, hidden: true, editable: false },
            { name: 'DisplayCode', index: 'DisplayCode', key: false, width: 50, hidden: false, editable: false },
            { name: 'CarName', index: 'CarName', key: false, width: 150, hidden: false, editable: false },
            { name: 'ModelNo', index: 'ModelNo', key: false, width: 30, hidden: false, editable: false, align: 'center'},
            { name: 'RegNo', index: 'RegNo', key: false, width: 80, hidden: false, editable: false },
            { name: 'EngineNo', index: 'EngineNo', key: false, width: 80, hidden: false, editable: false },
            { name: 'ChessiesNo', index: 'ChessiesNo', key: false, width: 80, hidden: false, editable: false },
            { name: 'YearOfMenufecture', index: 'YearOfMenufecture', key: false, width: 30, hidden: false, editable: false, align: 'center' },
            { name: 'RegYear', index: 'RegYear', key: false, width: 50, hidden: false, editable: false,align:'center' },
            { name: 'PurchaseDate', index: 'PurchaseDate', key: false, width: 80, hidden: false, editable: false },
            { name: 'RefCUserCode', index: 'RefCUserCode', key: false, width: 80, hidden: false, editable: false },
            { name: 'PurchasePrice', index: 'PurchasePrice', key: false, width: 60, hidden: false, editable: false, align: 'right' },
            { name: 'ServiceStatus', index: 'ServiceStatus', key: false, width: 80, hidden: true, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ctprev' class='glyphicon glyphicon-eye-open' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='del' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.9 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        pager: "#pagger_1",
        caption: "",
        footerrow: true,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "ctprev") {
                //alert(selectedRow.ExpenseCode)
                //JQExpenseCTList.jqGrid('saveRowcustom', rowid); JQExpenseCTList.jqGrid('restoreRow', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                //alert(selectedRow.CTId)
                location.href = rootPath + '/CarInformation/UpdateCr/' + selectedRow.CarCode;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/CarInformation/DeleteCr/' + selectedRow.CarCode;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {                
            //    return false; // don't select the row on click
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQGrid_1',
        Gridfooter: 'pagger_1',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}
function fnGridData() {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarInformationData',
        MethodName: 'CarList',
        Parm: [],
        GetJsonResultList: function (data) {
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}