var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Update Expense Category'); 
    obj.fnEnableReadOnly('CTId');
    
    $('form').submit(function (event) {
        event.preventDefault();        
        obj.fnPost({
            url: rootPath + '/ExpenseCTSettings/UpdateCT',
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
}