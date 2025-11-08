function CT_ManinController() {
    //==========Form Submitt===========
    this.fnPost = function (object) {
        fnLoadding()
        setTimeout(function () {
            var formdata = new FormData(object.form);
            var result = object.beforeSaveEvent(formdata);
            $.ajax({
                url: object.url,
                headers: { 'authToken': 'abcd123xyz'},
                type: 'POST',
                data: formdata,
                contentType: false,
                cache: false,
                processData: false,
                async: false,
                success: function (data) {
                    fnHideLoading();
                    object.afterSaveEvent(data);                    
                    //return false;
                },
                error: function (data) {
                    fnHideLoading();
                    object.errorSaveEvent(data);                    
                    //return false;
                }
            });
        }, 1000);
    };
    //==================== Post custom object===========
    this.fnPostCustomObj = function (object) {
        fnLoadding();
        //var obj = {};
        var postObj = object.beforeSaveEvent();
        if (postObj !== '') {
            $.ajax({
                url: object.url,
                headers: { 'authToken': 'abcd123xyz' },
                type: 'POST',
                data: postObj,
                dataType: 'json',
                async: false,
                success: function (data) {
                    fnHideLoading();
                    object.afterSaveEvent(data);
                },
                error: function (data) {
                    fnHideLoading();
                    object.afterErrorEvent(data);
                }
            });
        } else {
            object.EmptyObject();
        }

    };
    //================ Get Data From Controller==================
    this.fnGetDataFromController = function (object) {
        fnLoadding();
        setTimeout(function () {
            if (!object.values) {
                $.ajax({
                    url: object.url,
                    headers: { 'authToken': 'abcd123xyz' },
                    type: 'POST',
                    dataType: 'json',
                    async: false,
                    success: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);                        
                    },
                    error: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    }
                });
            }
            else if (object.values) {
                $.ajax({
                    url: object.url,
                    type: 'POST',
                    data: object.values,
                    dataType: 'json',
                    async: false,
                    success: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    },
                    error: function (data) {
                        fnHideLoading();
                        object.afterLoadFun(data);
                    }
                });
            }
        }, 1000);
        
        
        
    }
    //================= Retrive List Data (Handler)=============
    this.fnPostHandler = function (object) {
        fnLoadding();
        setTimeout(function () {
            $.ajax({
                url: rootPath + '/CustomDataHandler/DataHandler.ashx',
                type: 'POST',
                data: JSON.stringify({
                    'AssemblyName': object.AssemblyName,
                    'NameSpaceName': object.NameSpaceName,
                    'ClassName': object.ClassName,
                    'MethodName': object.MethodName,
                    'Parm': object.Parm
                }),
                dataType: 'json',
                contentType: 'application/json',
                success: function (data) {
                    fnHideLoading();
                    object.GetResultList(data);                    
                },
                error: function (data) {
                    fnHideLoading();
                    object.ErrorMessage(data);                    
                }
            });
        }, 1000);
        
    };
    //===============Retrive Jason List (Handler)======================
    this.fnPostHandlerJsonParse = function (object) {
        fnLoadding();
        setTimeout(function () {
            var result = [];
            $.ajax({
                url: rootPath + '/CustomDataHandler/DataHandler.ashx',
                type: 'POST',
                data: JSON.stringify({
                    'AssemblyName': object.AssemblyName,
                    'NameSpaceName': object.NameSpaceName,
                    'ClassName': object.ClassName,
                    'MethodName': object.MethodName,
                    'Parm': object.Parm
                }),
                dataType: 'json',
                contentType: 'application/json',
                success: function (data) {
                    for (i = 0; i < data.length; i++) {
                        var obj = JSON.parse(data[i]);
                        result.push(obj);
                    }
                    fnHideLoading();
                    object.GetJsonResultList(result);                    
                },
                error: function (data) {
                    fnHideLoading();
                    object.ErrorMessage(data.responseText);                    
                }
            });
        }, 1000);
       
    };
    
    //====================== combo box section ===================
    /**
     * *
     * Load combo box for view bag/view date/tempdata
     * @param {any} object
     */
    this.fnComboBoxViewBag = function (object) {
        object.select.empty();
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {

                for (i = 0; i < data.length; i++) {
                    var obj = JSON.parse(data[i]);
                    result.push(obj);
                }

                $.each(data,
                    function (i, item) {
                        object.select.append('<option value="' + data[i].Value + '">' + data[i].Text + '</option>');
                    });
            }
        });
    };
    //*****************************
    /**
     * *
     * Load combobox
     * @param {any} object
     */
    this.fnComboBox = function (object) {
        object.select.empty();
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                select.append('<option value="">"' + object.text + '"</option>');
                $.each(data,
                    function (i, item) {
                        object.select.append('<option value="' + data[i].key + '">' + data[i].val + '</option>');
                    });
            }
        });
    };
    //***********************************
    /**
     * *
     * load combobox by data handler
     * @param {any} object
     */
    this.fnHandlerComboBox = function (object) {
        object.select.empty();       
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {                
                $.each(data,
                    function (i, item) {
                        object.select.append('<option value="' + data[i].Value + '">' + data[i].Text + '</option>');
                    });
            }
        });
    }
    //*************************************
    /**
     * 
     * jq grid dropdown
     * @param {any} object
     */
    this.fnJQGridDropDown = function (object) {
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {               
                var res = {};
                for (i = 0; i < data.length; i++) {
                    res[data[i].Value] = data[i].Text;
                }
                object.DropdownObj(res);
            }
        });
    }
    this.fnJQGridDropDownMvcCT = function (object) {
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            async: false,
            success: function (data) {
                var res = {};
                for (i = 0; i < data.length; i++) {
                    res[data[i].Value] = data[i].Text;
                }
                return res;
            },
        });
    }
    //**********************************************
    //==================== end combo box section ===================

    //================= HTML Finder (with cutom fields)==================
    this.fnFinderCustFields = function (object) {
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                if (data.length > 0) {
                    var selectedValue = {};
                    var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px;"></div>');
                    var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control">';

                    var TABLE = '<table class="table table-finder" id="table-finder-data"></table>';
                    var THEAD = '<thead></thead>';
                    var TBODY = '<tbody></tbody>';

                    var thead, tbody = '';


                    thead += '<tr>';
                    for (i = 0; i < object.column.length; i++) {
                        thead += '<th class="coldisplay thalign">' + object.column[i].colname + '</th>';
                        $('th .thalign').css({ 'text-align': 'center' });
                    }
                    thead += '</tr>';
                    THEAD.append(thead);

                    tbody += '<tr>';
                    for (j = 0; j < data.length; j++) {
                        if (data[j][object.column[j].type] === 'date') {
                            tbody += '<td class="coldisplay tdalign">' + data[j][object.column[j].id] + '</td>';
                        }
                        else {
                            tbody += '<td class="coldisplay tdalign">' + data[j][object.column[j].id] + '</td>';
                        }
                        $('td .tdalign').css({ 'text-align': '' + data[j][object.column[j].align] + '' });
                    }
                    tbody += '</tr>';
                    TBODY.append(tbody);

                    TABLE.append(THEAD);
                    TABLE.append(TBODY);

                    $textAndPic.append(txtsearch);
                    $textAndPic.append(TABLE);

                    for (i = 0; i < object.column.length; i++) {
                        if (object.column[i].hide === true) {

                        }
                    }                    
                    BootstrapDialog.show({
                        title: object.title,
                        message: $textAndPic,
                        buttons: [{
                            label: 'OK',
                            action: function (dialogRef) {
                                for (var j = 0; j < object.ColumnVal.length; j++) {
                                    selectedValue[object.ColumnVal[j].id] = $(".table tr.selected").find("td").eq(j).html();
                                }
                                if (selectedValue != null)
                                    object.CallBackFunction(selectedValue);
                                dialogRef.close();
                            }
                        }, {
                            label: 'Cancel',
                            action: function (dialogRef) {
                                dialogRef.close();
                            }
                        }]
                    });

                    $(document).on("click", ".table tr", function (event) {
                        event.stopImmediatePropagation();
                        $(this).addClass('selected').siblings().removeClass('selected');
                    });

                    var index = 0;
                    $(document).on("click", ".table thead tr th", function () {
                        index = $(this).index();
                    });
                    $(document).on("keyup", "#myInput", function (e) {
                        var input, filter, table, tr, td, i;
                        input = document.getElementById("myInput");
                        filter = input.value.toUpperCase();
                        table = document.getElementById("table-finder-data");
                        tr = table.getElementsByTagName("tr");

                        // Loop through all table rows, and hide those who don't match the search query
                        for (i = 0; i < tr.length; i++) {
                            td = tr[i].getElementsByTagName("td")[index];
                            if (td) {
                                if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                    tr[i].style.display = "";
                                } else {
                                    tr[i].style.display = "none";
                                }
                            }
                        }
                    });
                }
                else {
                    object.ErrorMessage(data);
                }
            },
            error: function (data) {
               object.ErrorMessage(data);
            }
        });
    };
    //================= HTML Finder(with default fields)=================
    this.fnFinderDefault = function (object) {

    };
    //=============== Html Finder for report parm================
    this.fnFinderReportParm = function (object) {
        selectedValue = {};
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            success: function (data) {
                //*********************Modal*****************************
                var $textAndPic = '';
                $textAndPic = $('<div style="overflow-y:scroll;width:100%;max-height:400px;min-height:100px;"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control" style=";width:100%;top: 5;" >';
                $textAndPic.append(txtsearch);

                $textAndPic.append(data);
                $('table#tableData').css('table-layout', 'auto')
                $('table#tableData').css('width', '100%')
                //*************************************************** Text
                //$('#tableData tr').click(function (event) {
                //    alert($(this).attr('id')); //trying to alert id of the clicked row 
                //});
                BootstrapDialog.show({
                    title: 'Search Report Parameter',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            object.ParmValCallBack($(".table tr.selected").find("td").eq(0).html());
                            dialogRef.close();                           
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    e.stopImmediatePropagation();
                    //$(this).removeClass('selected');
                    $(this).addClass('selected').siblings().removeClass('selected');
                    return false;
                });


                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                });

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableData");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
            }
        });
    }

    this.fnFinderReportParmMultipleSelect = function (object) {
        selectedValue = [];
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            success: function (data) {
                //*********************Modal*****************************
                var $textAndPic = '';
                $textAndPic = $('<div style="overflow-y:scroll;width:100%;max-height:400px;min-height:100px;"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control" style=";width:100%;top: 5;" >';
                $textAndPic.append(txtsearch);

                $textAndPic.append(data);
                $('table#tableData').css('table-layout', 'auto')
                $('table#tableData').css('width', '100%')
                //*************************************************** Text
                //$('#tableData tr').click(function (event) {
                //    alert($(this).attr('id')); //trying to alert id of the clicked row 
                //});
                BootstrapDialog.show({
                    title: 'Search Report Parameter',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            //object.ParmValCallBack($(".table tr.selected").find("td").eq(0).html());
                            //dialogRef.close();

                            if ($(".table tr.selected").length === 0) {
                                $textAndPic.removeClass();
                                dialogRef.close();
                            }
                            else {
                                $(".table tr.selected").each(function () {
                                    selectedValue.push("''" + $(this).find('td:first').html() + "''");
                                });
                                if (selectedValue !== null) {
                                    object.ParmValCallBack(selectedValue);
                                    $textAndPic.removeClass();
                                    dialogRef.close();
                                }
                                else {
                                    $textAndPic.removeClass();
                                    dialogRef.close();
                                }
                            }
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    e.stopImmediatePropagation();                    
                    $(this).toggleClass('selected');
                    return false;
                });


                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                });

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableData");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
            }
        });
    }
    //================  utility section ===============
    /**
     * bind json with form object
     * ***
     * @param {any} formdata
     * @param {any} list
     * @param {any} objectname
     */
    this.fnaddListWithForm = function (formdata, list, objectname) {
        for (index = 0; index < list.length; ++index) {
            for (var key in list[index]) {
                var value = list[index][key];
                formdata.append(objectname + '[' + index + '].' + key, value);
            }
        }
        return formdata;
    };
    //********************************************
    /****
     * refresh form control 
     * */
    this.fnResetFormControl = function () {
        $('form').find('input:hidden,input:text, input:password, input:file, select, textarea').val('');
        $('form').find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
        $('form').find('select, textarea').empty();
    };
    this.fnDisableAllInput = function () {
        $("form :input").prop("disabled", true);
    }
    //**********************************
    this.fnDatePicker = function () {
        $('.date-picker').datepicker({
            format: dateformat,
            autoclose: true,
            todayHighlight: true
        });
    };
    this.fnPad = function (str, max) {
        str = str.toString();
        return str.length < max ? this.Pad("0" + str, max) : str;
    }
    this.fnCurrentdate = function () {
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : (fullDate.getMonth() + 1);
        var currentDate = this.fnPad(fullDate.getDate(), 2) + "/" + this.fnPad(twoDigitMonth, 2) + "/" + fullDate.getFullYear();
        return currentDate;
    }
    this.fnDisable = function (name) {
        $('#' + name.toLowerCase() + '').prop('disabled', true);
        $('#' + name + '').prop('disabled', true);
    }

    this.fnEnable = function (name) {
        $('#' + name.toLowerCase() + '').prop('disabled', false);
        $('#' + name + '').prop('disabled', false);
    }
    this.fnEnableReadOnly = function (name) {
        $('#' + name.toLowerCase() + '').prop('readonly', true);
        $('#' + name + '').prop('readonly', true);
    }
    this.fnDisableReadOnly = function (name) {
        $('#' + name.toLowerCase() + '').prop('readonly', true);
        $('#' + name + '').prop('readonly', false);
    }
    this.fnDisableClass= function(name) {
        $('.' + name.toLowerCase() + '').prop('disabled', true);
        $('.' + name + '').prop('disabled', true);
    }
    this.fnEnableClass = function (name) {
        $('.' + name.toLowerCase() + '').prop('disabled', false);
        $('.' + name + '').prop('disabled', false);
    }
    ///================== end utility section ===================

    this.fnPostrptParm = function (object) {
        fnLoadding();
        $.ajax({
            url: object.url,
            //headers: { 'authToken': abcd123xyz },
            type: 'POST',
            data: object.form,            
            contentType: false,       
            cache: false,             
            processData: false,
            async: false,
            success: function (data) {
                fnHideLoading();
                setTimeout(function () {
                    if (data === 0) {
                        window.open(rootPath + '/ReportViewer/ReportViewer.aspx?ReportName=' + object.rptUrl)
                    }
                    else {
                        fnError(data)
                    }                        
                }, 1000);
                return false;
            },
            error: function (obj) {
                fnHideLoading();
                setTimeout(function () {
                    fnError(obj)
                }, 1000);
                return false;
            }
        });

    };
    
}