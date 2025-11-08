using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.MANAGER.Reports.ImplementedClass
{
    public class ReportViewManager
    {
        public static DataTable GetReportData(String sqlString, IDbDataParameter[] objParam)
        {
            var reportDataSet = new DataTable();            
            using (GetWay _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    using (var reader = _getWay.ExecuteReader(sqlString, objParam))
                    {
                        while (!reader.IsClosed)
                        {
                            reportDataSet = DataReaderToDataTable(reader);
                        }
                        reader.Close();
                        _getWay.CloseCon();
                    }
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
            return reportDataSet;
        }

        public static DataTable DataReaderToDataTable(IDataReader reader)
        {

            try
            {
                DataTable table;
                do
                {
                    int fieldCount = reader.FieldCount;
                    table = new DataTable();
                    for (int i = 0; i < fieldCount; i++)
                    {
                        table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                    }
                    table.BeginLoadData();
                    var values = new Object[fieldCount];
                    while (reader.Read())
                    {
                        reader.GetValues(values);
                        table.LoadDataRow(values, true);
                    }
                    table.EndLoadData();

                } while (reader.NextResult());
                reader.Close();
                return table;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
