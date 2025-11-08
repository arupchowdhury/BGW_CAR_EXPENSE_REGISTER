var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
$(document).ready(function () {
    fnCaption('Depreciation Run');
    obj.fnDatePicker();
    JQGrid_1 = $('#JQGrid_1');
    fnJQList(JQGrid_1);
    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#process').click(function () {
        var date = $('#PostingDate').val();
        var period = $('#Period').val();
        fnGridData(date, period);
    })
    $('#PostingDate').on('changeDate', function (event) {
        event.stopPropagation();
        var date = $('#PostingDate').val();
        fnPeriod(date);
    });
    $('form').submit(function (event) {
        event.preventDefault();
        try {
            obj.fnPost({
                url: rootPath + '/YearlyDepriciation/RunYearDep',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    var selRowIds = JQGrid_1.jqGrid("getGridParam", "selarrrow");
                    var newJqobject = [];

                    for (var i = 0, len = selRowIds.length; i < len; i++) {
                        JQGrid_1.jqGrid('saveRowcustom', selRowIds[i])
                        newJqobject.push(JQGrid_1.jqGrid("getRowData", selRowIds[i]));
                        }
                    if (newJqobject.length !== 0) {                        
                        obj.fnaddListWithForm(formdata, newJqobject, 'yearlyDepriciations');
                    }
                  
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {
                        fnRefreshForm();
                        fnSuccess("Data has been saved successfully.")
                    }
                    else {
                        fnError(data);
                    }
                },
                errorSaveEvent: function (err) {
                    fnError(err);
                }
            });
        } catch (ex) {
            fnHideLoading();
            fnError(ex)
            return false;
        }
    });
});
// T2.YdepId,T2.PostingDate,T2.PeriodCode,T2.CarCode,T1.CarName,T2.OpeningDep,T2.CurrDep,T2.ClosingDep,
//T2.DepRate, T2.DepMasterId, DepUnit,OpeningVal
function fnJQList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['YdepId', 'PostingDate', 'PeriodCode', 'CarCode', 'CarName','OpeningVal', 'OpeningDep', 'CurrDep',
            'ClosingDep', 'DepRate', 'DepMasterId', 'DepUnit','UnitDep'],
        colModel: [
            { name: 'YdepId', index: 'YdepId', key: false, width: 80, hidden: true, editable: false },
            { name: 'PostingDate', index: 'PostingDate', key: false, width: 80, hidden: false, editable: false },
            { name: 'PeriodCode', index: 'PeriodCode', key: false, width: 80, hidden: false, editable: false },
            { name: 'CarCode', index: 'CarCode', key: false, width: 80, hidden: true, editable: false },
            { name: 'CarName', index: 'CarName', key: false, width: 80, hidden: false, editable: false },
            { name: 'OpeningVal', index: 'OpeningVal', key: false, width: 80, hidden: false, editable: false },
            { name: 'OpeningDep', index: 'OpeningDep', key: false, width: 80, hidden: false, editable: false },
            { name: 'CurrDep', index: 'CurrDep', key: false, width: 80, hidden: false, editable: false },
            { name: 'ClosingDep', index: 'ClosingDep', key: false, width: 80, hidden: false, editable: false },
            { name: 'DepRate', index: 'DepRate', key: false, width: 80, hidden: false, editable: false },
            { name: 'DepMasterId', index: 'DepMasterId', key: false, width: 80, hidden: true, editable: false },
            { name: 'DepUnit', index: 'DepUnit', key: false, width: 80, hidden: true, editable: false },
            { name: 'UnitDep', index: 'UnitDep', key: false, width: 80, hidden: false, editable: false },
            
        ],
        viewrecords: true, //glyphicon- pencil glyphicon glyphicon-pencil ace-icon fa fa-pencil
        height: '' + $(window).height() / 1.9 + '',
        rowNum: 1000000,
        //rowList: [10, 20, 30],
        pager: "#pagger_1",
        caption: "",
        footerrow: true,
        loadonce: false,
        multiselect: true,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                //rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");           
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
function fnRefreshForm() {
    obj.fnResetFormControl();
    JQGrid_1.jqGrid("clearGridData", true);
}
function fnGridData(date,period) {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Transaction',
        ClassName: 'YearlyDepriciationData',
        MethodName: 'YearlyDepriciationProcess',
        Parm: [date, period],
        GetJsonResultList: function (data) {
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
function fnPeriod(date) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'PeriodSettingsData',
        MethodName: 'Periodbydate',
        Parm: [date],
        GetResultList: function (data) {
            if (data !== null) {
                $('#Period').val(data.PeriodCode);
            }

        }
    });
}

//var rowIds = JQPFEmployee.jqGrid('getDataIDs');
//var selRowIds = JQPFEmployee.jqGrid("getGridParam", "selarrrow"), pfemployeelist = [];
//for (var i = 0, len = selRowIds.length; i < len; i++) {
//    JQPFEmployee.jqGrid('saveRowcustom', selRowIds[i])
//    pfemployeelist.push(JQPFEmployee.jqGrid("getRowData", selRowIds[i]));
//}