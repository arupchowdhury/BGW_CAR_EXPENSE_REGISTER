using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    public static class StaticInfo
    {
        //public static string DBDateFormat = ViewDateFormat();//"dd/MM/yyyy hh:mm:ss tt";
        public static string DBDateFormat = "yyyy/MM/dd hh:mm:ss tt";
        public const string _DateformatebdProp = "{0:dd/MM/yyyy}";
        public static string BDDate_Formate = "dd/MM/yyyy";
        public static string BDDateTime_Formate = "dd/MM/yyyy hh:mm:ss tt";

        public const string _DateformatebdPropDB = "{0:MM/dd/yyyy}";

        public const String _DateFormateDB = "{0:MM/dd/yyyy}";

        public static object DBFormatDate(this DateTime date)
        {
            var res = date.ToString(ViewDateFormat());
            return date.ToString(ViewDateFormat());
        }
        public static object BDFormatDate(this DateTime date)
        {
            try
            {
                return date.ToString(DBDateFormat);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
        public static string ViewDateFormat()
        {
            try
            {
                //string res = transaction.SPGetObject(new Variable(), string.Format("SELECT Description FROM tblVariable WHERE Name='ViewDate'")).Description;
                return DBDateFormat;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DateTime GlobalDateFormat(this DateTime date)
        {
            string newDateString = date.ToShortDateString();
            string[] dateSplit = newDateString.Split('/');
            StringBuilder datsBuilder = new StringBuilder();
            datsBuilder.Append(dateSplit[1]);
            //datsBuilder.Append("/");
            datsBuilder.Append(dateSplit[0]);
            //datsBuilder.Append("/");
            datsBuilder.Append(dateSplit[2]);

            //System.Globalization.CultureInfo us=new CultureInfo("en-us");

            //DateTime dt = Convert.ToDateTime(newDateString, us);

            IFormatProvider culture = new CultureInfo("en-US", true);
            DateTime dateVal = DateTime.ParseExact(datsBuilder.ToString(), "MMddyyyy", culture);

            return dateVal;
        }
    }
}
