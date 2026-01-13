using System;
using System.Data.SqlClient;
using Com.Wipro.HotelReservation.Bean;
using Com.Wipro.HotelReservation.Util;

namespace Com.Wipro.HotelReservation.Dao
{
    public class ReservationDAO
    {
        public int generateSequenceNumber()
        {
            using SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(Reservation_ID),1000) + 1 FROM RESERVATION_TBL", con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool validateRoom(string roomID)
        {
            using SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM ROOM_TBL WHERE Room_ID=@rid AND Status='Active'", con);
            cmd.Parameters.AddWithValue("@rid", roomID);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool checkRoomAvailability(string roomID, DateTime from, DateTime to)
        {
            using SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd = new SqlCommand(
                @"SELECT COUNT(*) FROM RESERVATION_TBL
                  WHERE Room_ID=@rid
                  AND (@from <= CheckOut_Date AND @to >= CheckIn_Date)", con);

            cmd.Parameters.AddWithValue("@rid", roomID);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            return Convert.ToInt32(cmd.ExecuteScalar()) == 0;
        }

        public bool reserveRoom(ReservationBean rb)
        {
            using SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO RESERVATION_TBL
                  VALUES (@id,@rid,@name,@cin,@cout,@rdate)", con);

            cmd.Parameters.AddWithValue("@id", generateSequenceNumber());
            cmd.Parameters.AddWithValue("@rid", rb.RoomID);
            cmd.Parameters.AddWithValue("@name", rb.GuestName);
            cmd.Parameters.AddWithValue("@cin", rb.CheckInDate);
            cmd.Parameters.AddWithValue("@cout", rb.CheckOutDate);
            cmd.Parameters.AddWithValue("@rdate", DateTime.Now);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
