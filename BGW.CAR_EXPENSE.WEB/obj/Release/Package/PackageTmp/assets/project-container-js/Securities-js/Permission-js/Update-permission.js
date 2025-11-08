var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
var format;
var flag = 0;
var printflag = 0;
$(document).ready(function () {
    fnCaption('Update access permission');
    obj.fnDatePicker();
    Menu($('#RefUserCode').val());
    setTimeout(function () {
        $('#demo_menu').easytree();
    }, 1000);
    
    $(document).on('click', 'span a', function () {
        //alert($(this).attr('href').replace('#/', '') + '---' + $('#RefUserCode').val())
        var menu_code = $(this).attr('href').replace('#/', '');
        if (menu_code != '/DashBoard/DashBoard') {
          
            Menu_obj($('#RefUserCode').val(), menu_code)
        }
    });

    $('form').submit(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Permission/Update_Permission',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
            },
            afterSaveEvent: function (data) {
                if (data === 0) {
                    $('#demo_menu').html("");
                    Menu($('#RefUserCode').val());
                    setTimeout(function () {
                        $('#demo_menu').easytree();
                    }, 1000);
                    //fnRefreshForm();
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
    $('#updateonly').click(function (event) {
        event.preventDefault();
        obj.fnPost({
            url: rootPath + '/Permission/Update_Permission',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
            },
            afterSaveEvent: function (data) {
                if (data === 0) {                    
                    //fnRefreshForm();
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
function fnGridData_Rpt_Parm() {
    var rowIds = '';
    var selRowIds = '';
    var rptchildlist = [];
    rowIds = JQGrid_1.jqGrid('getDataIDs');
    for (var i = 0, len = rowIds.length; i < len; i++) {
        JQGrid_1.jqGrid('saveRowcustom', selRowIds[i])
        rptchildlist.push(JQGrid_1.jqGrid("getRowData", selRowIds[i]));
    }
    return rptchildlist;
}
function Menu(user_id) {
    obj.fnGetDataFromController({
        url: rootPath + '/Permission/MenuList',
        values: { 'user_id': user_id},
        afterLoadFun: function (data) {
            $('#demo_menu').append(data);
        }
    });
}

function Menu_obj(user_id,menu_code) {
    obj.fnGetDataFromController({
        url: rootPath + '/Permission/PermissionObj',
        values: { 'user_id': user_id, 'menu_code': menu_code},
        afterLoadFun: function (data) {
            $('#RefActionCode').val(data.MenuCode);
            //$('#MenuName').html("")
            $('#SI').val(data.SI);
            $('#MenuName').val(data.MenuName);

            if (data.Authorize !== "Authorize") {
                $('#IsAuthorize').prop('checked', false)
            }
            else {
                $('#IsAuthorize').prop('checked', true)
            }
        }
    });
}

function fnLoadReportMenu(reportId) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
        ClassName: 'ReportData',
        MethodName: 'ReportMenuObj',
        Parm: [reportId],
        GetResultList: function (data) {
            $('#ReportPath').val(data.ReportPath);
        }
    });
}
