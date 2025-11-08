var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Add Car');
    obj.fnDatePicker();
    $('#addnew').click(function () {
        fnRefreshForm();
    });    

    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/CarInformation/InsertCr',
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
    fncboCrUser();
}
function fncboCrUser() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarUsersData',
        MethodName: 'cboCarUsers',
        Parm: [],
        select: $('#RefCUserCode')
    });
}