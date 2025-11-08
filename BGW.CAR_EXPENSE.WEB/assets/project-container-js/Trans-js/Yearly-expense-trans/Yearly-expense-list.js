var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Expense List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQYexList(JQGrid_1);
    setTimeout(function () {
        fnGridData();
    }, 100);
});
function updatePagerIcons(table) {
    var replacement =
    {
        'ui-icon-seek-first': 'ace-icon fa fa-angle-double-left bigger-140',
        'ui-icon-seek-prev': 'ace-icon fa fa-angle-left bigger-140',
        'ui-icon-seek-next': 'ace-icon fa fa-angle-right bigger-140',
        'ui-icon-seek-end': 'ace-icon fa fa-angle-double-right bigger-140'
    };
    $('.ui-pg-table:not(.navtable) > tbody > tr > .ui-pg-button > .ui-icon').each(function () {
        var icon = $(this);
        var $class = $.trim(icon.attr('class').replace('ui-icon', ''));

        if ($class in replacement) icon.attr('class', 'ui-icon ' + replacement[$class]);
    })
}
function fnJQYexList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['TransId', 'PostingDate', 'Journal_Ref', 'Journal_Type', 'Jtype_Name','Total Expense','Remarks', '||'],
        colModel: [
            { name: 'TransId', index: 'TransId', key: false, width: 80, hidden: true, editable: false },
            {
                name: 'PostingDate', index: 'PostingDate', key: false, width: 200, hidden: false, editable: false, sorttype: 'date', formatter: 'date',
                formatoptions: { srcformat: 'd/m/Y', newformat: 'd/m/Y' } },
            { name: 'JournalRef', index: 'JournalRef', key: false, width: 100, hidden: false, editable: false },
            { name: 'JournalType', index: 'JournalType', key: false, width: 200, hidden: true, editable: false },
            { name: 'JtypeName', index: 'JtypeName', key: false, width: 200, hidden: false, editable: false },
            { name: 'TotalExpense', index: 'TotalExpense', key: false, width: 200, hidden: false, editable: false },
            { name: 'Remarks', index: 'Remarks', key: false, width: 400, hidden: false, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ctprev' class='glyphicon glyphicon-eye-open' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='del' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        //sortname: 'TransId',        
        //sortorder: "asc",
        viewrecords: true,
        height: '' + $(window).height() / 1.9 + '',
        rowNum: 1000000,
        rowList: [10, 20, 30],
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
                location.href = rootPath + '/YearlyExpense/UpdateYearlyEx/' + selectedRow.TransId;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/YearlyExpense/DeleteYearlyEx/' + selectedRow.TransId;
            };           
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);
            var table = this;
            updatePagerIcons(table);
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
    footer.JQPagination({ pagger:'pagger_1'})

    var footer1 = new JQGridFooter();
    var index = 0;
    $(footer1.SelectorName({ GridName: 'JQGrid_1' })).click(function () {
        index = $(this).index();
       // alert(index);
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
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Transaction',
        ClassName: 'YearlyExpenseData',
        MethodName: 'YearlyExpenseList',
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