using System.Data.SqlClient;

namespace Com.Wipro.HotelReservation.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            string connectionString =
    "Server=localhost\\SQLEXPRESS;" +
    "Database=HotelReservationDB;" +
    "Trusted_Connection=True;" +
    "TrustServerCertificate=True;";


            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            return con;
        }
    }
}
