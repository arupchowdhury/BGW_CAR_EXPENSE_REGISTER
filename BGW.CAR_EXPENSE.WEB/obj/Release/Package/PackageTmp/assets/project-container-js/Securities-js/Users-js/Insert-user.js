var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Insert User');
    
    $('#addnew').click(function () {
        fnRefreshForm();
    });    
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Users/InsertUser',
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
    fncboRolls();
}
function fncboRolls() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Securities',
        ClassName: 'RollsData',
        MethodName: 'cboRolls',
        Parm: [],
        select: $('#RefRollId')
    });
}