using BGW.CAREXPENSE.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.CAREXPENSE.DATA.Securities
{
    public class LogInData
    {
        public UsersModel LogInObject(string username, string password)
        {
            using (var _getWay = new GetWay())
            {
                try
                {
                    _getWay.OpenCon();
                    var userobj = _getWay.CollectionObject(new UsersModel()).FirstOrDefault(e => e.UserName == username && e.Password == password);
                    _getWay.CloseCon();
                    return userobj;
                }
                catch (Exception ex)
                {
                    _getWay.CloseCon();
                    throw ex;
                }
            }
        }
    }
}
