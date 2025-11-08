<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewer.aspx.cs" Inherits="BGW.CAR_EXPENSE.WEB.ReportViewer.ReportViewer" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../assets/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../assets/css/jquery-ui.min.css" rel="stylesheet" />
    <script src="../assets/js/jquery-2.1.4.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>
</head>

<body>
    <form id="form1" runat="server">
        <div class="row">    
            <div class="col-md-12">               
                <rsweb:ReportViewer ID="ReportViewerMain" runat="server" Width="100%" Height="100%"> 
                   
                </rsweb:ReportViewer>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            </div>
            
        </div>
    </form>
</body>
</html>
