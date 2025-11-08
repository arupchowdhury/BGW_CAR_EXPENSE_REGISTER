var JQGrid_1;
var mydata = [];
var cbocardata;
var cboexpensehead;
function fnJQYexpenseList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['RowId', 'RefCarCode', 'RefExpenseCode', 'VendorName', 'Amount', 'RefTransId', 'RowRemark', 'EndDate', 'UnitAmt','TotalDays', '||'],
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
            { name: 'EndDate', index: 'EndDate', key: false, width: 200, hidden: true, editable: false },
            { name: 'UnitAmt', index: 'UnitAmt', key: false, width: 200, hidden: true, editable: false },
            { name: 'TotalDays', index: 'TotalDays', key: false, width: 200, hidden: true, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ok' class='glyphicon glyphicon-ok' style='color:blue'></a>|" +
                        "<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|" +
                        "<a href='#' id='refresh' class='glyphicon glyphicon-refresh' style='color:red'></a>|" +
                        "<a href='#' id='delete' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, width: 80, align: "center"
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
            if (cm[iCol].name === "LinkButton" && e.target.id === "delete") {
                //JQGrid_1.jqGrid('restoreRow', rowid)
                bootbox.confirm({
                    title: "Message",
                    message: "Are you sure want to delete this row?",
                    size: 'small',
                    buttons: {
                        cancel: {
                            label: '<i class="fa fa-times"></i> Cancel'
                        },
                        confirm: {
                            label: '<i class="fa fa-check"></i> Confirm'
                        }
                    },
                    callback: function (result) {
                        if (result === true) {
                            fnDeleteRow(selectedRow.RowId, rowid);
                        }
                    }
                });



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
        MethodName: 'cboExpenseHead_Yearly',
        Parm: [],
        DropdownObj: function (data) {
            cboexpensehead = data;
        }
    });
}
function fnDeleteRow(rowid,jqrowid) {
    obj.fnPostCustomObj({
        url: rootPath + '/YearlyExpense/DeleteYearlyExRow',
        beforeSaveEvent: function (obj) {
            return { 'rowid': rowid };
        },
        afterSaveEvent: function (data) {
            if (data === 0) {
                JQGrid_1.delRowData(jqrowid);
                JQGrid_1.jqGrid('saveRow');
            }
            else {
                fnError(data);
            }
        },
        afterErrorEvent: function (error) {
            fnError(error.statusText);
        },
        EmptyObject: function () {
            fnError('Object is empty');
        }
    });
}