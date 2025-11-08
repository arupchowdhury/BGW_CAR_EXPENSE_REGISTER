var JQGrid_1;
var mydata = [];
var cbocardata;
var cboexpensehead;
function fnJQCarUserList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['RowId', 'RefCarCode', 'RefExpenseCode', 'VendorName', 'Amount', 'RefTransId', 'RowRemark', '||'],
        colModel: [
            { name: 'RowId', index: 'RowId', key: false, width: 80, hidden: false, editable: false },
            {
                name: 'RefCarCode', index: 'RefCarCode', key: false, width: 200, hidden: false, editable: true, edittype: 'select',
                formatter: 'select', editoptions: {
                    value:cbocardata
                }
            },
            {
                name: 'RefExpenseCode', index: 'RefExpenseCode', key: false, width: 200, hidden: false, editable: true, edittype: 'select',
                formatter: 'select', editoptions: {
                    value: cboexpensehead
                }
            },            
            { name: 'VendorName', index: 'VendorName', key: false, width: 200, hidden: false, editable: true },
            { name: 'Amount', index: 'Amount', key: false, width: 200, hidden: false, editable: true },
            { name: 'RefTransId', index: 'RefTransId', key: false, width: 200, hidden: true, editable: false },
            { name: 'RowRemark', index: 'RowRemark', key: false, width: 200, hidden: false, editable: true },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ok' class='glyphicon glyphicon-ok' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='refresh' class='glyphicon glyphicon-refresh' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        viewrecords: true,
        height: '' + $(window).height() / 3.5 + '',
        rowNum: 1000000,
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

                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "ok") {
                JQGrid_1.jqGrid('saveRowcustom', rowid);
                var colSumTotalExpense = JQGrid_1.jqGrid("getCol", 'Amount', false, 'sum');
                $('#TotalExpense').val(colSumTotalExpense);
                return false;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {  
                JQGrid_1.jqGrid('editRow', rowid);
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "refresh") { 
                JQGrid_1.jqGrid('restoreRow', rowid)
                return false;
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
        edit: true,
        add: true,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}

function fncboCar() {    
    obj.fnJQGridDropDown({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarInformationData',
        MethodName: 'cboCars',
        Parm: [],
        DropdownObj: function (data) {
            cbocardata= data;
        }
    });
}
function fncboExpenseHead() {
    obj.fnJQGridDropDown({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'EnxpenseHeadData',
        MethodName: 'cboExpenseHead',
        Parm: [],
        DropdownObj: function (data) {
            cboexpensehead = data;
        }
    });
}