using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    public static class HtmlDataTable
    {
        public static String ModalFinderTbl(this DataSet ds)
        {
            try
            {
                string table = "<table class='table' id='tableDataA' style='border: 1px #DDD solid;'>";
                string thead = "<thead>";
                string tbody = "<tboby>";

                string trH = "";
                string tdH = "";
                string tr = "";
                string td = "";

                trH += "<tr>";
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                {
                    tdH += "<th>" + ds.Tables[0].Columns[i].ColumnName + "</th>";
                }
                trH += tdH;
                trH += "</tr>";
                thead += trH;
                thead += "</thead>";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    tr += "<tr>";
                    td = "";
                    for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                    {
                        if (ds.Tables[0].Rows[i][j].GetType().Name == "Int64" ||
                            ds.Tables[0].Rows[i][j].GetType().Name == "Int32" ||
                            ds.Tables[0].Rows[i][j].GetType().Name == "Decimal" ||
                            ds.Tables[0].Rows[i][j].GetType().Name == "decimal" ||
                            ds.Tables[0].Rows[i][j].GetType().Name == "bit")
                        {
                            td += "<td class='td' style='text-align:right;padding-right:5px'>";
                            td += ds.Tables[0].Rows[i][j].ToString();
                            td += "</td>";
                        }
                        else if (ds.Tables[0].Rows[i][j].GetType() == typeof(System.DateTime))
                        {
                            td += "<td class='td' style='text-align:left;padding-left:5px'>";
                            td += Convert.ToDateTime(ds.Tables[0].Rows[i][j]).ToString(StaticInfo.BDDate_Formate);
                            td += "</td>";
                        }
                        else
                        {
                            td += "<td class='td' style='text-align:left;padding-left:5px'>";
                            td += ds.Tables[0].Rows[i][j].ToString();
                            td += "</td>";
                        }


                    }
                    tr += td;
                    tr += "</tr>";

                }
                tbody += tr;
                tbody += "</tbody>";

                table += thead;
                table += tbody;
                table += "</table>";
                return table;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
