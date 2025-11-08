var obj = new CT_ManinController();
var JQGrid_1;
var mydata = [];
var format;
var flag = 0;
var printflag = 0;
$(document).ready(function () {
    fnCaption('View Report');
    obj.fnDatePicker();
    ReportMenu();   
    setTimeout(function () {
        $('#demo_menu').easytree();
    },1000)

    JQGrid_1 = $('#JQGrid_1')
    fnJQReportParmList(JQGrid_1);    
    $(document).on('click', 'span a', function () {
        var reportId = $(this).attr('href').replace('#/', '');
        if (reportId != '/DashBoard/DashBoard') {
            fnLoadReportMenu(reportId);
            fnGridData(reportId)
        }
    });

    $('#print').click(function (e) {
        e.stopPropagation();
        var form = document.getElementById('myForm');
        var formdata = new FormData(form);
        printflag = 1;
        var rptchildlist = $('#JQGrid_1').getRowData();
        //var rptchildlist = fnGridData_Rpt_Parm();
        obj.fnaddListWithForm(formdata, rptchildlist, 'rptchildlist');
        formdata.append('fileType', 'PRINT');
        printflag=0
        obj.fnPostrptParm({
            url: rootPath + '/ViewReport/ViewReportFile',
            form: formdata,
            rptUrl: $('#ReportPath').val()
        });
    });
    //ViewReportPdf
    $('#pdf').click(function (e) {
        e.stopPropagation();
        var form = document.getElementById('myForm');
        var formdata = new FormData(form);
        printflag = 1;
        var rptchildlist = $('#JQGrid_1').getRowData();

        obj.fnaddListWithForm(formdata, rptchildlist, 'rptchildlist');
        formdata.append('fileType', 'PDF');

        printflag=0
        obj.fnPostrptParm({
            url: rootPath + '/ViewReport/ViewReportFile',
            form: formdata,
            rptUrl: $('#ReportPath').val()
        });
    });
    //ViewReport Excel
    $('#excel').click(function (e) {
        e.stopPropagation();
        var form = document.getElementById('myForm');
        var formdata = new FormData(form);
        printflag = 1;
        var rptchildlist = $('#JQGrid_1').getRowData();
        
        obj.fnaddListWithForm(formdata, rptchildlist, 'rptchildlist');
        formdata.append('fileType', 'EXCEL');  

        printflag=0
        obj.fnPostrptParm({
            url: rootPath + '/ViewReport/ViewReportFile',
            form: formdata,
            rptUrl: $('#ReportPath').val()
        });
    });
    //ViewReport word
    $('#word').click(function (e) {
        e.stopPropagation();
        var form = document.getElementById('myForm');
        var formdata = new FormData(form);
        printflag = 1;
        var rptchildlist = $('#JQGrid_1').getRowData();
     

        obj.fnaddListWithForm(formdata, rptchildlist, 'rptchildlist');
        formdata.append('fileType', 'WORD');
        printflag = 0;
        obj.fnPostrptParm({
            url: rootPath + '/ViewReport/ViewReportFile',
            form: formdata,
            rptUrl: $('#ReportPath').val()
        });
    });

    //ViewReport image
    $('#image').click(function () {        
        var form = document.getElementById('myForm');
        var formdata = new FormData(form);
        printflag = 1;
        var rptchildlist = $('#JQGrid_1').getRowData();
        

        obj.fnaddListWithForm(formdata, rptchildlist, 'rptchildlist');
        formdata.append('fileType', 'IMAGE');

        printflag = 0;
        obj.fnPostrptParm({
            url: rootPath + '/ViewReport/ViewReportFile',
            form: formdata,
            rptUrl: $('#ReportPath').val()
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
function ReportMenu() {
    obj.fnGetDataFromController({
        url: rootPath + '/ViewReport/ReportMenu',
        values: {},
        afterLoadFun: function (data) {
            $('#demo_menu').append(data);
        }
    });
}

//function JQReportParamList(JQGrid_1) {
//    JQGrid_1.jqGrid({
//        url: rootPath + '/Report/GetReportParamByReportID',
//        postData: { ReportID: '0' },
//        datatype: "json",
//        mtype: 'GET',
//        colNames: ['ParmID', 'ReportID', 'Parameter Name', 'QueryString', 'Parameter Value', 'Commit|Cancel'],
//        colModel: [
//            { name: 'ParmID', index: 'ParmID', key: false, width: 100, hidden: true },
//            { name: 'ReportID', index: 'ReportID', key: false, width: 100, hidden: true },
//            { name: 'ParmName', index: 'ParmName', width: 200, editable: false, align: 'left' },
//            { name: 'QueryString', index: 'QueryString', width: 450, editable: false, edittype: 'textarea', align: 'left', hidden: true },
//            { name: 'ParmVal', index: 'ParmVal', width: 350, editable: true, align: 'left' },
//            {
//                name: 'LinkButton',
//                formatter: function (cellvalue, options, rowObject) {
//                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
//                }, sortable: false, align: 'left', width: 100, align: "center"
//            },
//        ],
//        sortname: 'ParmID',
//        viewrecords: true,
//        sortorder: "asc",
//        caption: "Parameter List",
//        rowNum: 10,
//        height: 'auto',
//        loadonce: false,
//        pager: "#JQReportpager",
//        footerrow: true,
//        userDataOnFooter: true,
//        beforeSelectRow: function (rowid, e) {
//            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
//            var $self = $(this),
//                $td = $(e.target).closest("td"),
//                rowid = $td.closest("tr.jqgrow").attr("id"),
//                iCol = $.jgrid.getCellIndex($td[0]),
//                cm = $self.jqGrid("getGridParam", "colModel");

//            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
//                jQuery('#JQReportParam').jqGrid('restoreRow', rowid)
//                return false; // don't select the row on click
//            }
//            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
//                //var selectedRow = JQProductionDetails.jqGrid('getRowData', rowid);
//                jQuery('#JQReportParam').jqGrid('saveRow', rowid)
//                return false;
//            }
//        },
//        //ondblClickRow: function (rowId, iRow, iCol, e) {
//        //    var selectedRow = JQReportParam.jqGrid('getRowData', rowId);
//        //    var QueryString = JQReportParam.jqGrid("getCell", rowId, 'QueryString');            
//        //    var res = ReportFinder(QueryString, rowId);
//        //},
//        onSelectRow: function (rowId, iRow, iCol, e) {
//            //$("#" + rowId + "_Date").datepicker({
//            //    dateFormat: 'dd/mm/yy',
//            //    constrainInput: false, showOn: 'button', buttonText: '...'
//            //});
//            ///JQReportParam.jqGrid("setCell", rowId, 'ParmVal', $(".ui-row-ltr td").datepicker());
//            //$("#datepicker").val(ParmVal)
//            //$('ParmVal').datepicker();

//            /*
//            var selectedRow = JQReportParam.jqGrid('getRowData', rowId);
//            var QueryString = JQReportParam.jqGrid("getCell", rowId, 'QueryString'); 
//            var res = ReportFinder(QueryString, rowId);
//            */
//        },
//        ondblClickRow: function (rowId, iRow, iCol, e) {
//            var selectedRow = JQReportParam.jqGrid('getRowData', rowId);
//            var QueryString = JQReportParam.jqGrid("getCell", rowId, 'QueryString');
//            var res = ReportFinder(QueryString, rowId);
//        },
//        loadComplete: function (data) {

//            var newWidth = JQReportParam.closest(".ui-jqgrid").parent().width();
//            JQReportParam.jqGrid("setGridWidth", newWidth, true);
//        },
//    });

//    var footer = new JQGridFooter();
//    footer.JGFooter({
//        GridName: 'JQReportParam',
//        Gridfooter: 'JQReportpager',
//        edit: true,
//        add: false,
//        del: false,
//        refresh: false,
//        view: false,
//        search: false
//    });
//}
function fnJQReportParmList(JQGrid_1) {
    JQGrid_1.jqGrid({
        data: mydata,
        datatype: 'local',
        colNames: ['ParmID', 'ReportID', 'Parameter', 'QueryString', 'ParmType', 'Value', 'MultiRowSelect', 'IsRequired','||'],
        colModel: [
            { name: 'ParmID', index: 'ParmID', key: false, width: 80, hidden: true, editable: false },
            { name: 'ReportID', index: 'ReportID', key: false, width: 200, hidden: true, editable: false },
            { name: 'ParmName', index: 'ParmName', key: false, width: 200, hidden: false, editable: false },
            { name: 'QueryString', index: 'QueryString', key: false, width: 200, hidden: true, editable: false },
            { name: 'ParmType', index: 'ParmType', key: false, width: 200, hidden: true, editable: false/*, unformat: getParmType*/ },            
            { name: 'ParmVal', index: 'ParmVal', key: false, width: 200, hidden: false, editable: true, unformat: pickVal, fomatter: 'checkboxcustom' },
            { name: 'MultiRowSelect', index: 'MultiRowSelect', key: false, width: 200, hidden: true, editable: false, formatter: 'ckeckbox', edittype: "checkbox", editoptions: { value: "true:false" } },
            { name: 'IsRequired', index: 'IsRequired', key: false, width: 200, hidden: true, editable: false, formatter: 'ckeckbox', edittype: "checkbox", editoptions: { value: "true:false" } },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<span id='ok' class='glyphicon glyphicon-ok' style='color:blue'></span>|<span id='edit' class='glyphicon glyphicon-pencil'  style='color:green;align:center' ></span>|<a href='#' id='refresh' class='glyphicon glyphicon-refresh' style='color:red'></a>";
                }, sortable: false, width: 60, align: "center"
            },

        ],
        viewrecords: true,
       // height: '' + $(window).height() / 3.5 + '',
        //rowNum: 20,
        //pager: "#pagger_1",
        caption: "",
        footerrow: false,
        loadonce: false,
        multiselect: false,
        userDataOnFooter: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQGrid_1.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),

                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.id === "ok") {
                JQGrid_1.jqGrid('saveRowcustom', rowid);
                return false;
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "edit") {                
                //$('#myTable').jqGrid('getCell', row_id, 'column_name');
                //$(cell).find('input[type=text]').datepicker({ format: 'yyyy-mm-dd', autoclose: true });
                //var flag;
                //flag = parseInt(JQGrid_1.jqGrid('getCell', rowid, 'ParmType'));
                //if (flag === 2) {
                //    setTimeout(function () {
                //        $(JQGrid_1.jqGrid('getCell', rowid, 'ParmType')).find('input[type=text]')
                //            .datepicker({ format: 'dd-mm-yyyy', autoclose: true });
                //    }, 0);
                //}
                //else if (flag === 3) {
                //}
                //else if (flag === 4) {
                //    JQGrid_1.jqGrid('getCell', rowid, 'ParmType').innerHTML = "<input type='check'/>"
                //}
                if (parseInt(JQGrid_1.jqGrid('getCell', rowid, 'ParmType')) !== 3) {
                    JQGrid_1.jqGrid('editRow', rowid);
                } 
               
            };
            if (cm[iCol].name === "LinkButton" && e.target.id === "refresh") {
                JQGrid_1.jqGrid('restoreRow', rowid)
                return false;
            };
        },
        loadComplete: function (data) {
            var newWidth = JQGrid_1.closest(".ui-jqgrid").parent().width();
            JQGrid_1.jqGrid("setGridWidth", newWidth, true);
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQGrid_1',
        Gridfooter: 'pagger_1',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}

function fnGridData(reportId) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
        ClassName: 'ReportData',
        MethodName: 'ReportParmList',
        Parm: [reportId],
        GetResultList: function (data) {
            JQGrid_1.jqGrid("clearGridData", true);
            JQGrid_1.jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: data
                }).trigger("reloadGrid");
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


////function getParmType(cellvalue, options, cell) {
////    if ($(cell).find('input[type=text]').val() === "1") {
////        flag = 1;
////    }
////    else if ($(cell).find('input[type=text]').val() === "2") {
////        flag = 2;
////    }
////    else if ($(cell).find('input[type=text]').val() === "3") {
////        flag = 3;
////    }
////    else if ($(cell).find('input[type=text]').val() === "4") {
////        flag = 4;
////    }   
////}
function pickVal(cellvalue, options, cell) {
    //options.rowId
    if (printflag == 0) {
        flag = parseInt(JQGrid_1.jqGrid('getCell', options.rowId, 'ParmType'))
    }
    else {
        flag = 0;
    }
    
    if (flag === 2) {
        setTimeout(function () {            
            $(cell).find('input[type=text]')
                .datepicker({ format: 'dd/mm/yyyy', autoclose: true });
        }, 0);
    }
    else if (flag === 3) {
        parm = JQGrid_1.jqGrid('getCell', options.rowId, 'QueryString')
        multiselect = JQGrid_1.jqGrid('getCell', options.rowId, 'MultiRowSelect'); 
        //link = JQGrid_1.jqGrid('getCell', options.rowId, 'LinkButton'); 

        obj.fnFinderReportParm({
            AssemblyName: 'BGW.CAREXPENSE.DATA',
            NameSpaceName: 'BGW.CAREXPENSE.DATA.Reports',
            ClassName: 'ReportData',
            MethodName: 'RptParmListTable',
            Parm: [parm],
            ParmValCallBack: function (Parmval) {
                JQGrid_1.jqGrid('setCell', options.rowId, 'ParmVal', '', '', '', true)
                JQGrid_1.jqGrid("setCell", options.rowId, 'ParmVal', (Parmval === '0') ? '' : Parmval);               
            }
        });       
       
    }
    else if (flag === 4) {
        //cell.innerHTML = "<input type='checkbox' role='checkbox' id='" + options.rowId + "_ParmVal' name='ParmVal' rowid='" + options.rowId + "' module='inline' class='editable inline - edit - cell ui - widget - content ui - corner - all' style=''>";
        //cell.outerHTML = "<td role='gridcell' style='' title='' aria-describedby='JQGrid_1_ParmVal'><input type='checkbox' role='checkbox' id='" + options.rowId + "_ParmVal' name='ParmVal' rowid='" + options.rowId + "' module='inline' class='editable inline - edit - cell  ui - corner - all' style=''></td>";
        //cell.formatter = 'checkbox'
        //cell.edittype ="checkbox"

        //jQuery.extend($.fn.fmatter, {
        //    checkboxcustom: function (cell, options, rowobject) {
        //        var checked = cell != 'N' ? " checked='checked' " : "";
        //        return "<input type=\"checkbox\" " + checked + " value=\"" + cell + "\" offval=\"N\"  onclick=\"checkboxsave()\" />";
        //    }
        //});

        //jQuery.extend($.fn.fmatter.checkboxcustom, {
        //    unformat: function (cell, options, cellobject) {
        //        var checked = $(cellobject).html().indexOf("checked", 0) != -1 ? "O" : "N";
        //        return checked;
        //    }
        //});
    }
    //outerHTML	"<td role="gridcell" style="" title="" aria-describedby="JQGrid_1_ParmVal"><input type="text" role="textbox" id="2_ParmVal" name="ParmVal" rowid="2" module="inline" class="editable inline - edit - cell ui - widget - content ui - corner - all" style="width: 96 %; "></td>"	string ui - widget - content


}
//jQuery.extend($.fn.fmatter, {
//    checkbox: function (cellvalue, options, rowdata) {
//        return 'checkbox';
//    }
//});


//jQuery.extend($.fn.fmatter, {
//    checkboxcustom: function (cellvalue, options, rowobject) {
//        var checked = cellvalue != 'N' ? " checked='checked' " : "";
//        return "<input type=\"checkbox\" " + checked + " value=\"" + cellvalue + "\" offval=\"N\"  onclick=\"checkboxsave()\" />";
//    }
//});

//jQuery.extend($.fn.fmatter.checkboxcustom, {
//    unformat: function (cellvalue, options, cellobject) {
//        var checked = $(cellobject).html().indexOf("checked", 0) != -1 ? "O" : "N";
//        return checked;
//    }
//});
//function pickDate(cellvalue, options, cell) {
//    setTimeout(function () {
//        $(cell).find('input[type=text]')
//            .datepicker({ format: 'yyyy-mm-dd', autoclose: true });
//    }, 0);
//}