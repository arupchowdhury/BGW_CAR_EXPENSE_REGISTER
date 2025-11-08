var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Yearly Expense Transaction');
    obj.fnDatePicker();
    JQGrid_1 = $('#JQGrid_1'); 

    fncboCar();  
    fncboExpenseHead();

    setTimeout(function () {
        fnJQYexpenseList(JQGrid_1);
        //obj.fnDisable('add_JQGrid_1');
    }, 100);

    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#PostingDate').on('changeDate', function (event) {
        event.stopPropagation();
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
                url: rootPath + '/YearlyExpense/InsertYearlyEx',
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
                    if (newJqobject.length === 0) {
                        fnHideLoading();
                        throw ("list must be non empty.")
                    }
                    else {
                        var colSumTotalExpense = JQGrid_1.jqGrid("getCol", 'Amount', false, 'sum');
                        $('#TotalExpense').val(colSumTotalExpense);
                        obj.fnaddListWithForm(formdata, newJqobject, 'yex1s');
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
            fnError(ex)
            return false;
        }       

    });        
});

function fnRefreshForm() {
    obj.fnResetFormControl();   
    fncboCar();
    fncboExpenseHead();
    fncboJournalType();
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
            if (data !== null) {                
                $('#Period').val(data.PeriodCode);
            }
            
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
function fncboJournalType() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'JournalTypeData',
        MethodName: 'cboJournalType',
        Parm: [],
        select: $('#JournalType')
    });
}
