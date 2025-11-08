var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Expense List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQCarUserList(JQGrid_1);
    setTimeout(function () {
        fnGridData();
    }, 100);

    //$('#JQGrid_1 table tr th').click(function () {
    //    alert('')
    //})
});

function fnJQCarUserList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['TransId', 'PostingDate', 'Journal_Ref', 'Journal_Type', 'Jtype_Name','Total Expense','Remarks', '||'],
        colModel: [
            { name: 'TransId', index: 'TransId', key: false, width: 80, hidden: true, editable: false },
            {
                name: 'PostingDate', index: 'PostingDate', sortable: true, key: false, width: 200, hidden: false, editable: false, sorttype: 'date', formatter: 'date',
                formatoptions: { srcformat: 'd/m/Y', newformat: 'd/m/Y' }},
            { name: 'JournalRef', index: 'JournalRef', sortable: true, key: false, width: 100, hidden: false, editable: false },
            { name: 'JournalType', index: 'JournalType', sortable: true, key: false, width: 200, hidden: true, editable: false },
            { name: 'JtypeName', index: 'JtypeName', sortable: true, key: false, width: 200, hidden: false, editable: false },
            { name: 'TotalExpense', index: 'TotalExpense', sortable: true, key: false, width: 200, hidden: false, editable: false, align:'right' },
            { name: 'Remarks', index: 'Remarks', sortable: true, key: false, width: 400, hidden: false, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ctprev' class='glyphicon glyphicon-eye-open' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='del' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        //sortname: 'TransId',        
        sortorder: "desc",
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
                location.href = rootPath + '/ExpenseEntry/UpdateEx/' + selectedRow.TransId;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/ExpenseEntry/DeleteEx/' + selectedRow.TransId;
            };           
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);
           

        },
        //cmTemplate: {sortable:fasle}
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
    footer.JQPagination({ pagger: 'pagger_1' })
    //alert($(footer.SelectorName({ GridName: 'JQGrid_1' })).selector)
   // var footer1 = new JQGridFooter();
    var index = 0;
    $(footer.SelectorName({ GridName: 'JQGrid_1' })).click(function () {
        index = $(this).index();
        //alert(index);
    });
    //$('#gview_JQGrid_1 table thead tr th').click(function () {
    //    index = $(this).index();
    //    alert(index);
    //})

    $(document).on("keyup", "#GInput", function (e) {
        footer.JQFilter({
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
        ClassName: 'ExpenseData',
        MethodName: 'ExpenseList',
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