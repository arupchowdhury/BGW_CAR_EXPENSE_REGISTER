var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Insert Report');
    obj.fnDatePicker();
    JQGrid_1 = $('#JQGrid_1');
    cboParmTypeList();   
    setTimeout(function () {
        fnJQReportParmList(JQGrid_1)        
    }, 100);

    $('#addnew').click(function () {
        fnRefreshForm();
    });
    $('#ModuleID').on('change', function () {
        fncboMenu($('#ModuleID').val());
    })

    $('form').submit(function (event) {
        event.preventDefault();
        try {
            obj.fnPost({
                url: rootPath + '/Reports/InsertReport',
                form: document.getElementById('myForm'),
                beforeSaveEvent: function (formdata) {
                    var rowIds = JQGrid_1.jqGrid('getDataIDs');
                    var newJqobject = [];
                    for (var i = 0, len = rowIds.length; i < len; i++) {
                        JQGrid_1.jqGrid('saveRowcustom', rowIds[i])
                        if (JQGrid_1.jqGrid("getCell", rowIds[i], 'ParmName') !== '')
                            newJqobject.push(JQGrid_1.jqGrid("getRowData", rowIds[i]));
                    }
                    if (newJqobject === '') {
                        throw ("list must be non empty.")
                    }
                    else {                        
                        obj.fnaddListWithForm(formdata, newJqobject, 'childModels');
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
    fncboModule();
    fncboMenu("0")
}