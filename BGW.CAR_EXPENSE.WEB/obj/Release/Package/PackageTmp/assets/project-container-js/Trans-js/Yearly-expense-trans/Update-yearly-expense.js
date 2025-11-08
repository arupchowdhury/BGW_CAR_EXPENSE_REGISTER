var obj = new CT_ManinController();
var mydata = [];
$(document).ready(function () {
    fnCaption('Yearly Expense Transaction');
    obj.fnDatePicker();
    JQGrid_1 = $('#JQGrid_1');

    fncboCar();
    fncboExpenseHead();
    
    setTimeout(function () {
        fnJQYexpenseList(JQGrid_1);
        var TransId = $('#TransId').val();
        fnGridData(TransId);
    }, 1000);   

    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#PostingDate').on('change', function () {
        var date = $('#PostingDate').val();
        fnPeriod(date);
        fnEndDateTotalDays(date);
    });

    $('form').submit(function (event) {
        event.preventDefault();
        var date = $('#PostingDate').val();
        fnEndDateTotalDays(date);
        try {
            obj.fnPost({
                url: rootPath + '/YearlyExpense/UpdateYearlyEx',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {   
                    var rowIds = JQGrid_1.jqGrid('getDataIDs');
                    var newJqobject = [];
                    for (var i = 0, len = rowIds.length; i < len; i++) {
                        JQGrid_1.jqGrid('saveRowcustom', rowIds[i])
                        if (JQGrid_1.jqGrid("getCell", rowIds[i], 'RefCarCode') !== ''
                            && JQGrid_1.jqGrid("getCell", rowIds[i], 'RefExpenseCode') !== ''
                            && JQGrid_1.jqGrid("getCell", rowIds[i], 'Amount') !== '')
                            newJqobject.push(JQGrid_1.jqGrid("getRowData", rowIds[i]));
                    }
                    if (newJqobject === '') {
                        throw ("list must be non empty.")
                    }
                    else {
                        var colSumTotalExpense = JQGrid_1.jqGrid("getCol", 'Amount', false, 'sum');
                        $('#TotalExpense').val(colSumTotalExpense);
                        obj.fnaddListWithForm(formdata, newJqobject, 'yex1s');
                        obj.fnaddListWithForm(formdata, colSumTotalExpense, 'TotalExpense');
                    }
                },
                afterSaveEvent: function (data) {
                    if (data === 0) {
                        fnRefreshForm();
                        fnSuccess("Data has been updated successfully.")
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
            fnError(ex)
            return false;
        }

    });
});

function fnRefreshForm() {
    obj.fnResetFormControl();
    fncboCar();
    fncboExpenseHead();
    JQGrid_1.jqGrid("clearGridData", true);
}
function fnPeriod(date) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'PeriodSettingsData',
        MethodName: 'Periodbydate',
        Parm: [date],
        GetResultList: function (data) {
           // res = data[0];
            $('#Period').val(data.PeriodCode);
        }
    });
}
function fnGridData(TransId) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Transaction',
        ClassName: 'YearlyExpenseData',
        MethodName: 'YearlyExpense1List',
        Parm: [TransId],
        GetResultList: function (data) {
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
        }
    });
}
function fnEndDateTotalDays(date) {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'PeriodSettingsData',
        MethodName: 'TodateAndDaysNo',
        Parm: [date],
        GetJsonResultList: function (data) {
            $("#EndDate").val(data[0].EndDate)
            $("#TotalDays").val(data[0].TotalDays)
        }
    })
}