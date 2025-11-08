var obj = new CT_ManinController();
var JQExpenseHDList;
var mydata = [];
$(document).ready(function () {
    fnCaption('Expense Head');

    JQExpenseHDList = $('#JQExpenseHDList');
    fnJQExpenseHDList(JQExpenseHDList);

    setTimeout(function () {
        fnGridData();
    }, 100);


    $("#excel").on("click", function () {
        JQExpenseHDList.jqGrid("exportToExcel", {
            includeLabels: true,
            includeGroupHeader: true,
            includeFooter: true,
            fileName: "Expense_Head_List.xlsx",
            maxlength: 40 // maxlength for visible string data 
        })
    });

    $("#pdf").on("click", function () {
        JQExpenseHDList.jqGrid("exportToPdf", {
            title: 'Expense Head',
            orientation: 'portrait',
            //pageSize: 'A4',
            description: '',
            customSettings: null,
            download: 'download',
            includeLabels: true,
            includeGroupHeader: true,
            includeFooter: true,
            fileName: "Expense_Head_List.pdf"
        })
    })





});
// T0.ExpenseCode,T0.RefCTId,T1.CategoryName,T0.ExpenseName
function fnJQExpenseHDList(JQExpenseHDList) {
    JQExpenseHDList.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['Expense Code', 'Ex-CT-Code', 'Category', 'Expense Name', '||'],
        colModel: [
            { name: 'ExpenseCode', index: 'ExpenseCode', key: false, width: 80, hidden: false, editable: false },
            { name: 'RefCTId', index: 'RefCTId', key: false, width: 80, hidden: false, editable: false },
            { name: 'CategoryName', index: 'CategoryName', key: false, width: 200, hidden: false, editable: false },
            { name: 'ExpenseName', index: 'ExpenseName', key: false, width: 200, hidden: false, editable: false },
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
        rowList: [10, 20, 30],
        pager: "#ExHDpagger",
        caption: "",
        footerrow: true,
        loadonce: true,
        multiselect: false,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQExpenseHDList.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "ctprev") {
                alert(selectedRow.ExpenseCode)
                //JQExpenseCTList.jqGrid('saveRowcustom', rowid); JQExpenseCTList.jqGrid('restoreRow', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                //alert(selectedRow.CTId)
                location.href = rootPath + '/ExpenseHead/UpdateHead/' + selectedRow.ExpenseCode;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/ExpenseHead/DeleteHead/' + selectedRow.ExpenseCode;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {                
            //    return false; // don't select the row on click
            //};
        },
        loadComplete: function (data) {
            var newWidth = JQExpenseHDList.closest(".ui-jqgrid").parent().width();
            JQExpenseHDList.jqGrid("setGridWidth", newWidth, true);
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQExpenseHDList',
        Gridfooter: 'ExHDpagger',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
    footer.JQPagination({ pagger: 'ExHDpagger' })
}
function fnGridData() {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'EnxpenseHeadData',
        MethodName: 'ExHeadListJson',
        Parm: [],
        GetJsonResultList: function (data) {
            JQExpenseHDList.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}