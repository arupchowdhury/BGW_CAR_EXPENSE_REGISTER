var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Yearly Manual Depreciation List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQList(JQGrid_1);
    setTimeout(function () {
        fnGridData();
    }, 100);
});

function fnJQList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['YdepId', 'PostingDate', 'PeriodCode', 'CarCode', 'Car_Name', 'OpeningVal', 'OpeningDep', 'CurrDep',
            'ClosingDep', 'DepRate', 'DepMasterId', 'DepUnit','||'],
        colModel: [
            { name: 'YdepId', index: 'YdepId', key: false, width: 80, hidden: true, editable: false },
            { name: 'PostingDate', index: 'PostingDate', key: false, width: 80, hidden: false, editable: false },
            { name: 'PeriodCode', index: 'PeriodCode', key: false, width: 40, hidden: false, editable: false, align: 'center'},
            { name: 'CarCode', index: 'CarCode', key: false, width: 80, hidden: true, editable: false },
            { name: 'CarName', index: 'CarName', key: false, width: 100, hidden: false, editable: false },
            { name: 'OpeningVal', index: 'OpeningVal', key: false, width: 50, hidden: false, editable: false, align: 'right'},
            { name: 'OpeningDep', index: 'OpeningDep', key: false, width: 50, hidden: false, editable: false, align: 'right'},
            { name: 'CurrDep', index: 'CurrDep', key: false, width: 50, hidden: false, editable: false, align: 'right' },
            { name: 'ClosingDep', index: 'ClosingDep', key: false, width: 50, hidden: false, editable: false, align: 'right' },
            { name: 'DepRate', index: 'DepRate', key: false, width: 40, hidden: false, editable: false,align:'right' },
            { name: 'DepMasterId', index: 'DepMasterId', key: false, width: 80, hidden: true, editable: false },
            { name: 'DepUnit', index: 'DepUnit', key: false, width: 80, hidden: true, editable: false },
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

            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                location.href = rootPath + '/YearlyDepriciation/UpdateManualYearDep/' + selectedRow.YdepId;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/YearlyDepriciation/DeleteManualYearDep/' + selectedRow.YdepId;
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
}
function fnGridData() {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Transaction',
        ClassName: 'YearlyDepriciationData',
        MethodName: 'YearlyDepriciations',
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