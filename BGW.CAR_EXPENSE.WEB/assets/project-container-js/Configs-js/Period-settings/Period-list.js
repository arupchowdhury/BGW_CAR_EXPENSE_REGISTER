var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Car users');
    JQGrid_1 = $('#JQGrid_1');
    fnJQPeriodList(JQGrid_1);

    setTimeout(function () {
        fnGridData();
    }, 100);
});
//Id,PeriodCode,PeriodName,FromDate,ToDate,Lock formatter: 'checkbox'
function fnJQPeriodList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['Id', 'PeriodCode', 'PeriodName', 'FromDate', 'ToDate', 'Lock','||'],
        colModel: [
            { name: 'Id', index: 'Id', key: false, width: 80, hidden: false, editable: false },
            { name: 'PeriodCode', index: 'PeriodCode', key: false, width: 100, hidden: false, editable: false },
            { name: 'PeriodName', index: 'PeriodName', key: false, width: 100, hidden: true, editable: false },
            { name: 'FromDate', index: 'FromDate', key: false, width: 100, hidden: false, editable: false },
            { name: 'ToDate', index: 'ToDate', key: false, width: 100, hidden: false, editable: false },
            { name: 'Lock', index: 'Lock', key: false, width: 60, hidden: false, editable: false, formatter: 'checkbox',align:'center' },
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
                location.href = rootPath + '/PeriodSettings/UpdatePeriod/' + selectedRow.Id;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/PeriodSettings/DeletePeriod/' + selectedRow.Id;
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
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'PeriodSettingsData',
        MethodName: 'Periods',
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