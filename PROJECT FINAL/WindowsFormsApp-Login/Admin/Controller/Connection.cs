using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace WindowsFormsApp_Login
{
    class Connection
    {
        public static string stringConnection = @"Data Source=ADMIN-PC;Initial Catalog=QuanLyAppTracNghiem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(stringConnection);
        }
    }
}
