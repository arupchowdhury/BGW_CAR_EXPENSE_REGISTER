var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Add Car User');
    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/CarUsers/InsertCrUser',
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
    fncboDesignation();
    fncboDivision();
}
function fncboDesignation() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'DesignationData',
        MethodName: 'cboDesignation',
        Parm: [],
        select: $('#Designation')
    });
}

function fncboDivision() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'DivisionData',
        MethodName: 'cboDivision',
        Parm: [],
        select: $('#Division')
    });
}