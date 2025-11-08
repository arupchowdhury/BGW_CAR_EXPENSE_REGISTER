var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Fuel Consuption List');
    JQGrid_1 = $('#JQGrid_1');
    fnJQFuelConsumptionList(JQGrid_1);

    setTimeout(function () {
        fnGridData();
    }, 100);

    $("#excel").on("click", function () {
        JQGrid_1.jqGrid("exportToExcel", {
            includeLabels: true,
            includeGroupHeader: true,
            includeFooter: true,
            fileName: "Fuel_Consuptions.xlsx",
            maxlength: 40 // maxlength for visible string data 
        })
    });

    $("#pdf").on("click", function () {
        JQGrid_1.jqGrid("exportToPdf", {
            title: 'Fuel Consuptions',
            orientation: 'portrait',
            //pageSize: 'A4',
            description: '',
            customSettings: null,
            download: 'download',
            includeLabels: true,
            includeGroupHeader: true,
            includeFooter: true,
            fileName: "Fuel_Consuptions.pdf"
        })
    })
});
// T0.FtransId,T0.PostingDate,T0.RefCarCode,T1.CarName,T0.Quantity,T0.Remarks,T0.PeriodCode
function fnJQFuelConsumptionList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['SI', 'Car_Code', 'Car_Name', 'Posting_Date', 'Quantity(Ltr)', 'Period','Remarks', '||'],
        colModel: [
            { name: 'FtransId', index: 'FtransId', key: false, width: 30, hidden: true, editable: false },
            { name: 'RefCarCode', index: 'RefCarCode', key: false, width: 40, hidden: true, editable: false },
            { name: 'CarName', index: 'CarName', key: false, sortable: true, width: 100, hidden: false, editable: false },
            {
                name: 'PostingDate', index: 'PostingDate', key: false, sortable: true, width: 80, hidden: false, editable: false, sorttype: 'date', formatter: 'date',
                formatoptions: { srcformat: 'd/m/Y', newformat: 'd/m/Y' } },
            { name: 'Quantity', index: 'Quantity', key: false, sortable: true, width: 80, hidden: false, editable: false,align:'right' },
            { name: 'PeriodCode', index: 'PeriodCode', key: false, sortable: true, width: 80, hidden: false, editable: false,align:'center' },
            { name: 'Remarks', index: 'Remarks', key: false, sortable: true, width: 80, hidden: false, editable: false },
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
        pager: "#pagger_1",
        caption: "",
        //footerrow: true,
        loadonce: false,
        multiselect: false,
        //userDataOnFooter: true,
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
                location.href = rootPath + '/FuelConsumption/UpdateFC/' + selectedRow.FtransId;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "del") {
                location.href = rootPath + '/FuelConsumption/DeleteFC/' + selectedRow.FtransId;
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
    footer.JQPagination({ pagger: 'pagger_1' })
    var index = 0;
    $(footer.SelectorName({ GridName: 'JQGrid_1' })).click(function () {
        index = $(this).index();
    });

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
        ClassName: 'FuelConsumptionData',
        MethodName: 'FuelConsumptionList',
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