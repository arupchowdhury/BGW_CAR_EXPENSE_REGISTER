var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Update Fuel Consumption');
    obj.fnDatePicker();    
    $('#PostingDate').on('changeDate', function (event) {
        event.stopPropagation();
        var date = $('#PostingDate').val();
        fnPeriod(date);
    });
    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/FuelConsumption/UpdateFC',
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
    fncboCar();
}
function fncboCar() {
    obj.fnHandlerComboBox({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarInformationData',
        MethodName: 'cboCars',
        Parm: [],
        select: $('#RefCarCode')
    });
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
                $('#PeriodCode').val(data.PeriodCode);
            }

        }
    });
}