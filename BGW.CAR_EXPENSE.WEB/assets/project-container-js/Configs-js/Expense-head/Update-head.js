var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Update Expense Head');
    obj.fnEnableReadOnly('ExpenseCode');
    
    var rfctid;
    $('#RefCTId').click(function () {
        rfctid = $('#RefCTId').val();
    }).change(function () {
        $('#RefCTId').val(rfctid)
    })
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/ExpenseHead/UpdateHead',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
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

    });
});
function fnRefreshForm() {
    obj.fnResetFormControl();
    fncboExCT();
    obj.fnDisableAllInput();
    obj.fnEnable('back');
}
function fncboExCT() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'EnxpenseHeadData',
        MethodName: 'cboExCategory',
        Parm: [],
        select: $('#RefCTId')
    });
}