using BGW.CAREXPENSE.MANAGER.Reports.ImplementedClass;
using BGW.CAREXPENSE.MODEL.Reports;
using BGW.CAREXPENSE.MODEL.ViewModel.Report;
using Microsoft.Ajax.Utilities;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace BGW.CAR_EXPENSE.WEB.ReportViewer
{
    public partial class ReportViewer : System.Web.UI.Page
    {
        List<PreViewReportModel> prmModelList;
        List<PreViewReportModel> prm_req;
        LocalReport rep;
        string name = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                prmModelList = new List<PreViewReportModel>();
                prm_req = new List<PreViewReportModel>();
                var list = Session["ParameterList"] as List<PreViewReportModel>;
                if (list != null)
                {
                    foreach (var prm in Session["ParameterList"] as List<PreViewReportModel>)
                    {
                        PreViewReportModel model = new PreViewReportModel();
                        model.ParmName = prm.ParmName;
                        model.ParmVal = prm.ParmVal;
                        prmModelList.Add(model);
                    }
                }
                else
                {
                    prmModelList = null;
                }
                
                var reportName = Convert.ToString(Request.QueryString["ReportName"]);
                name = reportName.Replace(".rdl", "");               
                rep = ReportViewerMain.LocalReport;
                rep.ReportPath = Server.MapPath(reportName).Replace("ReportViewer", "Reports");
                
                LoadReportDataSet(rep, prmModelList);
                rep.SubreportProcessing += Rep_SubreportProcessing;
                rep.Refresh();

                if (Session["file"].ToString() != "PRINT")
                {
                    ExportFile(Session["file"].ToString());
                    rep.Dispose();
                }
                Session.Remove("ParameterList");
                Session.Remove("file");               
            }
        }
        private void Rep_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (e.ReportPath == null || e.ReportPath==string.Empty)
                return;
            Sub_Report_DataSet(e);
        } 
        private void LoadReportDataSet(LocalReport localReport, List<PreViewReportModel> reportParamList)
        {
            try
            {
                XmlNodeList xmlDataSet = GetCustomNodeList("DataSet", localReport);
                XmlNodeList ndSearchList = null;

                var rptCommandText = "";
                localReport.DataSources.Clear();
                foreach (XmlNode xmlTable in xmlDataSet)
                {
                    CommandType cmdType;
                    var dataSetName = xmlTable.Attributes["Name"].InnerText;
                    try
                    {
                        if (xmlTable["Query"]["CommandType"].InnerText == "StoredProcedure")
                            cmdType = CommandType.StoredProcedure;
                    }
                    catch
                    {
                        cmdType = CommandType.Text;
                    }
                    rptCommandText = xmlTable["Query"]["CommandText"].InnerText;
                    //For Parameters
                    try
                    {
                        ndSearchList = xmlTable["Query"]["QueryParameters"].ChildNodes;
                    }
                    catch { ndSearchList = null; }
                    if (ndSearchList != null)
                    {
                        foreach (XmlNode xmlParam in ndSearchList)
                        {
                            var parmNameWithAt = xmlParam.Attributes["Name"].InnerText.ToString();
                            var parmName = parmNameWithAt.Substring(1, parmNameWithAt.Length - 1);
                            var paramValue = "";

                            var nameOfProperty = parmName;
                            if (reportParamList != null)
                            {
                                foreach (var prm in reportParamList)
                                {
                                    if (prm.ParmName.ToString() == nameOfProperty)
                                    {
                                        paramValue = (prm.ParmVal==null)?null: prm.ParmVal.ToString();
                                        prm_req.Add(new PreViewReportModel { ParmName=prm.ParmName,ParmVal=prm.ParmVal});
                                    }
                                        
                                }
                                var param = new ReportParameter(parmName, paramValue);
                                localReport.SetParameters(param);
                            }

                        }
                    }
                    //For Fields
                    try
                    {
                        ndSearchList = xmlTable["Fields"].ChildNodes;
                    }
                    catch { ndSearchList = null; }

                    var ds = new ReportDataSource { Name = dataSetName };
                    var sqlParameter = loadSourceData(localReport);

                    var QueryStr = string.Empty;
                    foreach (var prm in reportParamList)
                    {
                        if (prm.ParmVal != null && prm_req.Find(e => e.ParmName == prm.ParmName) == null)
                        {
                            QueryStr += $" {prm.ParmName}='{prm.ParmVal}' ";
                            QueryStr += " AND";
                        }

                    }
                    QueryStr =(QueryStr!="")? QueryStr.Remove(QueryStr.Length - 3):QueryStr;
                    DataSet dss = new DataSet();
                    DataTable dataTable = ReportViewManager.GetReportData(rptCommandText, sqlParameter);
                    dss.Tables.Add(dataTable);                   
                    dss.Tables[0].DefaultView.RowFilter = QueryStr;
                    ds.Value = dss.Tables[0].DefaultView;
                    //ds.Value=ReportViewManager.GetReportData(rptCommandText, sqlParameter).DefaultView.RowFilter= QueryStr;
                    localReport.DataSources.Add(ds);
                }
                
            }
            catch (Exception ex)
            {
                //return RedirectToRouteResult();
                //Response.Redirect($"/ViewReport/ReportView/'{ex.Message}'");
                //Response.Redirect()
                throw (ex);
            }
        } 
        private void Sub_Report_DataSet(SubreportProcessingEventArgs e)
        {
            try
            {
                XmlNodeList ndSearchList = null;
                var rptCommandText = "";               
                XmlNodeList xml_Sub_DataSet = GetCustomNodeList("DataSet", Server.MapPath(e.ReportPath + ".rdlc").Replace("ReportViewer", "Reports"));
                List<ReportParameter> parmlist = new List<ReportParameter>();

                foreach (ReportParameterInfo parm in e.Parameters)
                {
                    var param_obj = new ReportParameter(parm.Name, parm.Values[0]);
                    parmlist.Add(param_obj);
                }
                XmlNodeList xml_Sub_db_Set = GetCustomNodeList("DataSet", Server.MapPath(e.ReportPath + ".rdlc").Replace("ReportViewer", "Reports"));
                foreach (XmlNode xml_sub_ds in xml_Sub_db_Set)
                {
                    CommandType cmdType;
                    var dataSetName = xml_sub_ds.Attributes["Name"].InnerText;

                    try
                    {
                        if (xml_sub_ds["Query"]["CommandType"].InnerText == "StoredProcedure")
                            cmdType = CommandType.StoredProcedure;
                    }
                    catch
                    {
                        cmdType = CommandType.Text;
                    }
                    rptCommandText = xml_sub_ds["Query"]["CommandText"].InnerText;


                    try
                    {
                        ndSearchList = xml_sub_ds["Fields"].ChildNodes;
                    }
                    catch { ndSearchList = null; }

                    var ds = new ReportDataSource { Name = dataSetName };
                    var sqlParameter = loadSourceData(e);

                    DataSet dss = new DataSet();
                    DataTable dataTable = ReportViewManager.GetReportData(rptCommandText, sqlParameter);                   
                    dss.Tables.Add(dataTable);                    
                    ds.Value = dss.Tables[0].DefaultView;
                    e.DataSources.Add(ds);
                }                
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private XmlDocument xmlDocument = null;
        private XmlNodeList GetCustomNodeList(String rdlcTagName, string path)
        {


            try
            {
                if (xmlDocument != null)
                {
                    xmlDocument = new XmlDocument();
                    try
                    {
                        xmlDocument.Load(path);
                    }
                    catch { }
                }

                XmlNodeList nodList = xmlDocument.GetElementsByTagName(rdlcTagName);
                return nodList;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        private XmlNodeList GetCustomNodeList(String rdlcTagName, LocalReport localReport)
        {


            try
            {
                if (xmlDocument == null)
                {
                    xmlDocument = new XmlDocument();
                    try
                    {
                        xmlDocument.Load(localReport.ReportPath);
                    }
                    catch { }
                }

                XmlNodeList nodList = xmlDocument.GetElementsByTagName(rdlcTagName);
                return nodList;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        private IDbDataParameter[] loadSourceData(SubreportProcessingEventArgs e)
        {
            IDbDataParameter[] sqlParam;
            sqlParam = new IDbDataParameter[e.Parameters.Count];

            var reportParamList = e.Parameters;

            var i = 0;
            foreach (var param in reportParamList)
            {
                sqlParam[i] = new SqlParameter();
                sqlParam[i].ParameterName = param.Name;
                if (param.Values.Count > 0)
                    sqlParam[i].Value = param.Values[0];
                else
                    sqlParam[i].Value = "";

                i++;
            }

            return sqlParam;
        }
        private IDbDataParameter[] loadSourceData(LocalReport localReport)
        {
            IDbDataParameter[] sqlParam;
            sqlParam = new IDbDataParameter[localReport.GetParameters().Count];

            var reportParamList = localReport.GetParameters();

            var i = 0;
            foreach (var param in reportParamList)
            {
                sqlParam[i] = new SqlParameter();
                sqlParam[i].ParameterName = param.Name;
                if (param.Values.Count > 0)
                    sqlParam[i].Value = param.Values[0];
                else
                    sqlParam[i].Value = "";

                i++;
            }

            return sqlParam;
        }
        public string Path;
        public void Export()
        {
            Path = "";
            Warning[] warnings = null;
            string[] streamids = null;
            string mimeType = null;
            string encoding = null;
            string extension = null;
            byte[] bytes = ReportViewerMain.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);           
            ShowPdf(bytes);
        }
        public void ShowPdf(byte[] FileBuffer)
        {            
            if (FileBuffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", FileBuffer.Length.ToString());
                Response.BinaryWrite(FileBuffer);
            }
        }
        #region File export region date: '2020-10-04'
        public void ExportFile(string fileType)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string contentType;
                string encoding;
                string extension;

                //Export the RDLC Report to Byte Array.
                byte[] bytes = ReportViewerMain.LocalReport.Render(fileType, null, out contentType, out encoding, out extension, out streamIds, out warnings);
                DownloadFile(bytes, contentType, extension);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DownloadFile(byte[] FileBuffer, string contentType, string extension)
        {
            try
            {
                if (FileBuffer != null)
                {
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.ContentType = contentType;
                    //Response.AddHeader("content-length", FileBuffer.Length.ToString());
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + name + "." + extension);
                    Response.BinaryWrite(FileBuffer);
                    Response.Flush();
                    Response.End();                   
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}