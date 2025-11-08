var JQGrid_1;
var mydata = [];
var cboParmType;
///ParmID,ReportID,ParmName,QueryString,ParmType
function fnJQReportParmList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['ParmID', 'ReportID', 'ParmName', 'QueryString', 'ParmType', 'MultiRowSelect','IsRequired','||'],
        colModel: [
            { name: 'ParmID', index: 'ParmID', key: false, width: 80, hidden: true, editable: false },            
            { name: 'ReportID', index: 'ReportID', key: false, width: 200, hidden: true, editable: false },
            { name: 'ParmName', index: 'ParmName', key: false, width: 200, hidden: false, editable: true },
            { name: 'QueryString', index: 'QueryString', key: false, width: 200, hidden: false, editable: true },
            {
                name: 'ParmType', index: 'ParmType', key: false, width: 100, hidden: false, editable: true, edittype: 'select',
                formatter: 'select', editoptions: {
                    value: cboParmType
                }
            },
            { name: 'MultiRowSelect', index: 'MultiRowSelect', key: false, width: 200, hidden: false, editable: true, formatter: 'ckeckbox', edittype: "checkbox", editoptions: { value: "true:false" } },
            { name: 'IsRequired', index: 'IsRequired', key: false, width: 200, hidden: false, editable: true, formatter: 'ckeckbox', edittype: "checkbox", editoptions: { value: "true:false" } },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' id='ok' class='glyphicon glyphicon-ok' style='color:blue'></a>|<a href='#' id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ><span ></a>|<a href='#' id='refresh' class='glyphicon glyphicon-refresh' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },
        ],
        viewrecords: true,
        height: '' + $(window).height() / 3.5 + '',
        rowNum: 20,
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

function cboParmTypeList() {
    obj.fnJQGridDropDown({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'ReportParmTypeData',
        MethodName: 'cboRptParmtype',
        Parm: [],
        DropdownObj: function (data) {
            cboParmType = data;
        }
    });
}

function fncboModule() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
        ClassName: 'ReportData',
        MethodName: 'cboReportModule',
        Parm: [],
        select: $('#ModuleID')
    });
}
function fncboMenu(moduleid) {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
        ClassName: 'ReportData',
        MethodName: 'cboReportMenu',
        Parm: [moduleid],
        select: $('#ParentID')
    });
}