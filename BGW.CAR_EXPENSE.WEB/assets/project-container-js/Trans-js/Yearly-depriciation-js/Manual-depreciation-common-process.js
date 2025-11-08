$(document).ready(function () {
    $('#calculation').click(function () {
        var CarCode = $('#CarCode').val();
        var PostingDate = $('#PostingDate').val();
        var OpeningVal = $('#OpeningVal').val();        
        var OpeningDep = $('#OpeningDep').val();

        fnCalculateDepManual(CarCode, PostingDate, OpeningVal, OpeningDep)
    })
})
function fnCalculateDepManual(CarCode, PostingDate, OpeningVal, OpeningDep) {
    obj.fnPostHandlerJsonParse({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.Transaction',
        ClassName: 'YearlyDepriciationData',
        MethodName: 'CalculateYearlyDepManual',
        Parm: [CarCode, PostingDate, OpeningVal, OpeningDep],
        GetJsonResultList: function (data) {
            //alert(data[0].CurrDep);
            $('#CurrDep').val(data[0].CurrDep);
            $('#ClosingDep').val(data[0].ClosingDep);
            $('#UnitDep').val(data[0].UnitDep);
        }
    });
}