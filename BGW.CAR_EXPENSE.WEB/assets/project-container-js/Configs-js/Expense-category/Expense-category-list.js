var obj = new CT_ManinController();
var JQExpenseCTList;
var mydata = [];
$(document).ready(function () {
    fnCaption('Expense Category');

    JQExpenseCTList = $('#JQExpenseCTList');
    fnJQExpenseCTList(JQExpenseCTList);
   
    setTimeout(function () {        
        fnGridData();        
    }, 100);
});
function fnJQExpenseCTList(JQExpenseCTList) {
    JQExpenseCTList.jqGrid({
        data: mydata,
        datatype: 'local',        
        colNames: ['Category Code', 'Category Name', '||'],
        colModel: [
            { name: 'CTId', index: 'CTId', key: false, width: 80, hidden: false, editable: true },
            { name: 'CategoryName', index: 'CategoryName', key: false, width: 200, hidden: false, editable: true },            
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
        pager: "#ExCTpagger",
        caption: "",
        footerrow: true,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQExpenseCTList.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            
            if (cm[iCol].name === "LinkButton" && e.target.id === "ctprev") {
                alert(selectedRow.CTId)
                //JQExpenseCTList.jqGrid('saveRowcustom', rowid); JQExpenseCTList.jqGrid('restoreRow', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {
                //alert(selectedRow.CTId)
                location.href = rootPath + '/ExpenseCTSettings/UpdateCT/' + selectedRow.CTId;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/ExpenseCTSettings/DeleteCT/' + selectedRow.CTId;
            };
            //if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {                
            //    return false; // don't select the row on click
            //};
        },
        loadComplete: function (data) {            
            var newWidth = JQExpenseCTList.closest(".ui-jqgrid").parent().width();
            JQExpenseCTList.jqGrid("setGridWidth", newWidth, true);
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQExpenseCTList',
        Gridfooter: 'ExCTpagger',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}
function fnGridData() {    
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'ExpenseCategoryData',
        MethodName: 'ExCategoryList',
        Parm: [],
        GetResultList: function (data) {
            JQExpenseCTList.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}