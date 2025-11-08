var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Update Manual Depreciation');
    obj.fnDatePicker();
    //$('#addnew').click(function () {
    //    fnRefreshForm();
    //});
    $('#PostingDate').on('changeDate', function (event) {
        event.stopPropagation();
        var date = $('#PostingDate').val();
        fnPeriod(date);
    });
    $('#CarCode').change(function (e) {
        e.stopPropagation();
        var carcode = $('#CarCode').val();
        fnDepMasterObj(carcode);
    });
    $('#CurrDep').blur(function () {
        var openval = parseFloat($('#OpeningVal').val());
        var curdep = parseFloat($('#CurrDep').val());
        var closing = openval - curdep;
        $('#ClosingDep').val(closing);
    });

    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/YearlyDepriciation/UpdateManualYearDep',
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
    fncboCars();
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
function fnDepMasterObj(carcode) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'DepriciationData',
        MethodName: 'Depriciation_Obj_By_Car',
        Parm: [carcode],
        GetResultList: function (data) {
            if (data !== null) {
                //DepId,CarCode,BaseValue,DeductionRate,DeductUnit                
                $('#DepMasterId').val(data.DepId);
                $('#DepUnit').val(data.DeductUnit);
                $('#OpeningVal').val(data.BaseValue)
                $('#DepRate').val(data.DeductionRate)
                $('#DepRate').val(data.DeductionRate)
            }

        }
    });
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