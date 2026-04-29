using System.Configuration;
using Microsoft.Data.SqlClient;

namespace JuiceShopAppnew
{
    public static class DBHelper
    {
        public static string ConString =
            ConfigurationManager.ConnectionStrings["JuiceShopDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConString);
        }
    }
}