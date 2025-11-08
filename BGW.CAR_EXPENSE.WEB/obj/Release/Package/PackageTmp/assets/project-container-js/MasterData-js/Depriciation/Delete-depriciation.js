var obj = new CT_ManinController();
$(document).ready(function () {
    fnCaption('Delete Depriciation');
    $('form').submit(function (event) {
        event.preventDefault();
        bootbox.confirm({
            title: "Message",
            message: "Are you sure want to delete?",
            size: 'small',
            buttons: {
                cancel: {
                    label: '<i class="fa fa-times"></i> Cancel'
                },
                confirm: {
                    label: '<i class="fa fa-check"></i> Confirm'
                }
            },
            callback: function (result) {
                if (result === true) {
                    obj.fnPost({
                        url: rootPath + '/Depriciation/DeleteDepriciation',
                        form: document.getElementById('myForm'),
                        beforeSaveEvent: function (formdata) {
                        },
                        afterSaveEvent: function (data) {
                            if (data === 0) {
                                fnRefreshForm();
                                fnSuccess("Data has been deleted successfully.")
                            }
                            else {
                                fnError(data);
                            }
                        },
                        errorSaveEvent: function (err) {
                            fnError(err);
                        }
                    });
                }
            }
        });
    });
});

function fnRefreshForm() {
    obj.fnResetFormControl();
    obj.fnDisableAllInput();
    obj.fnEnable('back');
}