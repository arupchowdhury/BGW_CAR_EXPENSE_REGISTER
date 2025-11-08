var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Expense Transaction');
    obj.fnDatePicker();
    JQGrid_1 = $('#JQGrid_1');
    fncboCar();  
    fncboExpenseHead();
    setTimeout(function () {
        fnJQCarUserList(JQGrid_1);
        obj.fnDisable('add_JQGrid_1');
    }, 100);

    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#PostingDate').on('changeDate', function (event) {
        event.stopPropagation();
        var date = $('#PostingDate').val();
        fnPeriod(date);
    });

    $('form').submit(function (event) {
        event.preventDefault();
        try {
            obj.fnPost({
                url: rootPath + '/ExpenseEntry/InsertEx',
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
                        obj.fnaddListWithForm(formdata, newJqobject, 'expense1s');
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
    JQGrid_1.jqGrid("clearGridData", true);
    fncboCar();
    fncboExpenseHead();   
    fncboJournalType();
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
//function fncboCars() {
//    obj.fnHandlerComboBox({
//        AssemblyName: 'BGW.CAREXPENSE.DATA',
//        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
//        ClassName: 'CarInformationData',
//        MethodName: 'cboCars',
//        Parm: [],
//        select: $('#CarCode')
//    });
//}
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