var dateFormat;
var timeFormat;
var rootPath = GetRootPath();
var projectTitle;
///==========  root path===========
function GetRootPath() {
    var scripts = document.getElementsByTagName('script');
    var path = scripts[scripts.length - 1].src.split('?')[0];
    path = path.split('/').slice(0, -4).join('/');
    return path;
}
///===========  caption==========
function fnCaption(name) {
    $('#caption').append("<a href='#'>" + name + "</a>");
}
//============== alert message =============
function fnLoadding() {
    var htmlfade = '<div id ="fade" class="col-lg-12 col-md-12 col-sm-12 col-xs-12 center"></div >'
    var htmlmodal = '<div id="modal" class="center-div"><img id="loader" src="' + rootPath + '/assets/images/Double Ring.gif" /></div>'
    
    $('body').append(htmlfade);
    $('body').append(htmlmodal);

    $('#fade').height($(window).height())
    $('#fade').fadeIn()
    $('#modal').fadeIn()    
      
}
function fnHideLoading() {
    setTimeout(function () {
        $('#fade').fadeOut("slow")
        $('#modal').fadeOut("slow") 
    }, 1000);
    $('#fade').remove();
    $('#modal').remove();
}
function fnSuccess(object) {
    var htmlalertbox =
        '<div class="alert alert-success alert-dismissible fade in" id="success" style="margin-left: 0px; max-height: 100px;min-height:80px; border-top: solid thin #ccc; bottom: 0; width: 100%; position: fixed; z-index: 900; padding: 2px 0 2px 1px;margin-bottom:0px">'
        + '<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>'
        + '<strong> Information!</strong> ' + object + ''
        + '</div >'
    $('body').append(htmlalertbox)
   
    $('#success').fadeIn("slow");
    setTimeout(function () {
        $('#success').fadeOut("slow");
        $('#success').remove();
    }, 3000);
}
function fnWarning(object) {    
    var htmlalertbox =
        '<div class="alert alert-warning alert-dismissible fade in" id="warning" style="margin-left: 0px; max-height: 100px;min-height:80px; border-top: solid thin #ccc; bottom: 0; width: 100%; position: fixed; z-index: 900; padding: 2px 0 0px 1px;margin-bottom:0px">'
        + '<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>'
        + '<strong> Warning!</strong> ' + object + ''
        + '</div >'
    $('body').append(htmlalertbox)

    $('#warning').fadeIn("slow");
    //setTimeout(function () {
    //    $('#warning').fadeOut("slow");
    //    $('#warning').remove();
    //}, 3000);

}
function fnError(object) {
    var htmlalertbox =
        '<div class="alert alert-danger alert-dismissible fade in" id="danger" style="margin-left: 0px; max-height: 100px;min-height:80px; border-top: solid thin #ccc; bottom: 0; width: 100%; position: fixed; z-index: 900; padding: 2px 2% 0px 1px;margin-bottom:0px">'
        + '<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>'
        + '<strong> Error!</strong> ' + object + ''
        + '</div >'
    $('body').append(htmlalertbox)

    $('#danger').fadeIn("slow");
    //setTimeout(function () {
    //    $('#warning').fadeOut("slow");
    //    $('#warning').remove();
    //}, 3000);
}
//================= end alert message ==================
// ================  static fiels ======================
var dateformat = 'dd/mm/yyyy';


