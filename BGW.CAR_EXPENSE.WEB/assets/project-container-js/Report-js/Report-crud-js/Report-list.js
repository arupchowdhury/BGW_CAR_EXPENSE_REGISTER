var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Report List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQReportList(JQGrid_1);
    setTimeout(function () {
        fnGridData();
    }, 100);
});
//T0.ReportID,T1.ModuleName Module,T2.DisplayName Menu,T0.DisplayName Report,T0.ReportPath
function fnJQReportList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['ReportID', 'Module', 'Menu', 'Report', 'ReportPath','||'],
        colModel: [
            { name: 'ReportID', index: 'ReportID', key: false, width: 80, hidden: false, editable: false },
            { name: 'Module', index: 'Module', key: false, width: 200, hidden: false, editable: false },
            { name: 'Menu', index: 'Menu', key: false, width: 100, hidden: false, editable: false },
            { name: 'Report', index: 'Report', key: false, width: 200, hidden: false, editable: false },
            { name: 'ReportPath', index: 'ReportPath', key: false, width: 200, hidden: false, editable: false },           
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ctprev' class='glyphicon glyphicon-eye-open' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='del' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        sortname: 'TransId',
        sortorder: "asc",
        viewrecords: true,
        height: '' + $(window).height() / 1.9 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        pager: "#pagger_1",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),

                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "ctprev") {
                //JQExpenseCTList.jqGrid('saveRowcustom', rowid); JQExpenseCTList.jqGrid('restoreRow', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                location.href = rootPath + '/Reports/UpdateReport/' + selectedRow.ReportID;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/Reports/DeleteReport/' + selectedRow.ReportID;
            };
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

    var footer1 = new JQGridFooter();
    var index = 0;
    $(footer1.SelectorName({ GridName: 'JQGrid_1' })).click(function () {
        index = $(this).index();
        alert(index);
    });

    $(document).on("keyup", "#GInput", function (e) {
        footer1.JQFilter({
            myInput: 'GInput',
            GridName: 'JQGrid_1',
            index: index
        });
    });
}
function fnGridData() {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
        ClassName: 'ReportData',
        MethodName: 'ReportList',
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