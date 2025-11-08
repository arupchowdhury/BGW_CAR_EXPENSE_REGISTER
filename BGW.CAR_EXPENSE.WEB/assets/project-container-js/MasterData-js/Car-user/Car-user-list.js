var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Car users');
    JQGrid_1 = $('#JQGrid_1');
    fnJQCarUserList(JQGrid_1);

    setTimeout(function () {
        fnGridData();
    }, 100);
});

function fnJQCarUserList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['User Code', 'User Name', 'Designation-Code', 'Designation','Division', '||'],
        colModel: [
            { name: 'UserCode', index: 'UserCode', key: false, width: 80, hidden: true, editable: false },
            { name: 'CUserName', index: 'CUserName', key: false, width: 200, hidden: false, editable: false },
            { name: 'Designation', index: 'Designation', key: false, width: 200, hidden: true, editable: false },
            { name: 'DesignationName', index: 'DesignationName', key: false, width: 200, hidden: false, editable: false },
            { name: 'Division', index: 'Division', key: false, width: 200, hidden: false, editable: false },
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
                location.href = rootPath + '/CarUsers/UpdateCrUser/' + selectedRow.UserCode;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/CarUsers/DeleteCrUser/' + selectedRow.UserCode;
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
        ClassName: 'CarUsersData',
        MethodName: 'CarUserList',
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