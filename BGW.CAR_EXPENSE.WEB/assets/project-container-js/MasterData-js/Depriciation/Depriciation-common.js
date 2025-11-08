function fnCarObject(carcode) {
    obj.fnPostHandler({
        AssemblyName: 'BGW.CAREXPENSE.DATA',
        NameSpaceName: 'BGW.CAREXPENSE.DATA.MasterData',
        ClassName: 'CarInformationData',
        MethodName: 'CarObj',
        Parm: [carcode],
        GetResultList: function (data) {            
            $('#BaseValue').val(data.PurchasePrice)
        }
    });
}