var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Add Expense Head');
    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/ExpenseHead/InsertHead',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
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

    });
});
function fnRefreshForm() {
    obj.fnResetFormControl();
    fncboExCT();
}
function fncboExCT() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'ExpenseCategoryData',
        MethodName: 'cboExCategory',
        Parm: [],
        select: $('#RefCTId')
    });
}