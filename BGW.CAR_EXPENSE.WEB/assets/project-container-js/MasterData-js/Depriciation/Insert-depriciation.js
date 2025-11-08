var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Insert Depriciation');

    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#CarCode').change(function (e) {
        e.preventDefault();
        fnCarObject($('#CarCode').val());
    });
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Depriciation/InsertDepriciation',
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
    fncboCars();
    fncboDepUnits();
}
function fncboCars() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarInformationData',
        MethodName: 'cboCars',
        Parm: [],
        select: $('#CarCode')
    });
}
function fncboDepUnits() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Configurations',
        ClassName: 'DepUnitsData',
        MethodName: 'cboDepUnits',
        Parm: [],
        select: $('#DeductUnit')
    });
}