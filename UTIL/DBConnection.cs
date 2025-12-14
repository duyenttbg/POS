using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace POS.UTIL
{
    public static class DBConnection
    {
        public static string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\HI\POS.mdf"";Integrated Security = True; Connect Timeout = 30" ;
        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection Connection = new SqlConnection(ConnectionString);
                return Connection;
            }
            catch (Exception ex)
            {
                throw new Exception("lỗi kết nối đến csdl:\n" + ex.Message);
            }
        }

        internal static void Open()
        {
            throw new NotImplementedException();
        }
    }
}

