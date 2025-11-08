function JQGridFooter() {
    this.JGFooter = function (object) {
        jQuery("#" + object.GridName + "").jqGrid("navGrid", "#" + object.Gridfooter + "",
            {
                edit: object.edit,
                editicon: 'ace-icon fa fa-pencil blue',
                add: object.add,
                addicon: 'ace-icon fa fa-plus-circle purple',
                del: object.del,
                delicon: 'ace-icon fa fa-trash-o red',
                search: object.search,
                searchicon: 'ace-icon fa fa-search orange',
                refresh: object.refresh,
                refreshicon: 'ace-icon fa fa-refresh green',
                view: object.view,
                viewicon: 'ace-icon fa fa-search-plus grey',
            }
            //{ addParams: { position: "last" } } 
        );
        $("#add_" + object.GridName + "").on("click", function () {
            $('.ui-widget-overlay').css({ 'z-index': '0', 'background': 'rgba(0,0,0,0)', 'display': 'none' });
            $('#editmod' + object.GridName + '').css({ 'display': 'none' })
            $("#" + object.GridName + "").jqGrid('addRow', { position: 'last' });

        });

        //-******************delete options*******************************  , { position: "last" }
        $('#del_' + object.GridName + '').on('click', function () {
            $('.ui-widget-overlay').css({ 'z-index': '0', 'background': 'rgba(0,0,0,0)', 'display': 'none' });
            $('#delmod' + object.GridName + '').css({ 'display': 'none' });
            var myGrid = $('#' + object.GridName + ''),
                selectedRowId = jQuery('#' + object.GridName + '').jqGrid('getGridParam', 'selrow'),
                cellValue = jQuery('#' + object.GridName + '').jqGrid('getCell', selectedRowId, 'id');
            $('#' + object.GridName + '').delRowData(selectedRowId);
            jQuery('#' + object.GridName + '').jqGrid('saveRow');

        });
        //-******************Edit options*******************************
        jQuery("#edit_" + object.GridName + "").click(function () {
            $('.ui-widget-overlay').css({ 'z-index': '0', 'background': 'rgba(0,0,0,0)', 'display': 'none' });
            $('#editmod' + object.GridName + '').css({ 'display': 'none' });
            var myGrid = $('#' + object.GridName + ''),
                selectedRowId = jQuery('#' + object.GridName + '').jqGrid('getGridParam', 'selrow'),
                cellValue = jQuery('#' + object.GridName + '').jqGrid('getCell', selectedRowId, 'id');
            //$('#' + GridName + '').delRowData(selectedRowId);

            jQuery('#' + object.GridName + '').jqGrid('editRow', selectedRowId);
            //this.disabled = 'true';
            //jQuery("#sved1,#cned1").attr("disabled", false);
        });
    }

    /**
     * *
     * Grid filtering
     */
    //this.SelectorName = function (object) {
    //    return 'table .cs' + object.GridName + ' thead tr th';
    //}

    this.SelectorName = function (object) {
        return '#gview_' + object.GridName + ' thead tr th';
    }

    this.JQFilter = function (object) {

        var input, filter, table, tr, td, i;
        input = document.getElementById(object.myInput);
        filter = input.value.toUpperCase();

        tr = $('#' + object.GridName + ' tr');
        // Loop through all table rows, and hide those who don't match the search query
        for (i = 1; i < tr.length; i++) {
            td = tr[i].getElementsByTagName("td")[object.index];
            if (td) {
                if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                    tr[i].style.display = "";
                } else {
                    tr[i].style.display = "none";
                }
            }
        }
    }

    this.JQPagination = function (object) {
        $("#first_" + object.pagger + " span").addClass('fa fa-angle-double-left');
        $("#prev_" + object.pagger + " span").addClass('fa fa-angle-left');
        //$("#prev_pagger_1 span").addClass('fa fa-angle-left');

        $("#next_" + object.pagger + " span").addClass('fa fa-angle-right');
        //$("#next_pagger_1 span").addClass('fa fa-angle-right');
        //$("#last_pagger_1 span").addClass('fa fa-angle-double-right');
        $("#last_" + object.pagger + " span").addClass('fa fa-angle-double-right');
    };
}

