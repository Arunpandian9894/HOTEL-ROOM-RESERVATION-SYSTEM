using System;
using Com.Wipro.HotelReservation.Bean;
using Com.Wipro.HotelReservation.Dao;
using Com.Wipro.HotelReservation.Util;

namespace Com.Wipro.HotelReservation.Service
{
    public class HotelReservationMain
    {
        ReservationDAO dao = new ReservationDAO();

        // View room details
        public string viewRoom(string roomID)
        {
            try
            {
                if (dao.validateRoom(roomID))
                    return "ROOM DETAILS FOUND";
                else
                    return "INVALID ROOM ID";
            }
            catch
            {
                return "ERROR";
            }
        }

        // Reserve room
        public string reserve(ReservationBean? rb)
        {
            try
            {
                if (rb == null)
                    return "INVALID";

                if (!dao.validateRoom(rb.RoomID))
                    return "INVALID ROOM ID";

                if (rb.CheckInDate >= rb.CheckOutDate)
                    return "INVALID DATES";

                if (!dao.checkRoomAvailability(rb.RoomID, rb.CheckInDate, rb.CheckOutDate))
                    throw new RoomAlreadyReservedException();

                return dao.reserveRoom(rb) ? "SUCCESS" : "FAILURE";
            }
            catch (RoomAlreadyReservedException ex)
            {
                return ex.ToString();
            }
            catch
            {
                return "ERROR";
            }
        }

        // 🔴 MODIFIED MAIN METHOD (USER INPUT)
        public static void Main(string[] args)
        {
            HotelReservationMain app = new HotelReservationMain();
            ReservationBean rb = new ReservationBean();

            Console.WriteLine("----- HOTEL ROOM RESERVATION -----");

            // 1. View room
            Console.Write("Enter Room ID to view: ");
            string roomId = Console.ReadLine() ?? "";

            Console.WriteLine(app.viewRoom(roomId));

            // 2. Reservation input
            Console.WriteLine("\n----- RESERVE ROOM -----");

            Console.Write("Enter Room ID: ");
            rb.RoomID = Console.ReadLine() ?? "";

            Console.Write("Enter Guest Name: ");
            rb.GuestName = Console.ReadLine() ?? "";

            Console.Write("Enter Check-In Date (yyyy-mm-dd): ");
            rb.CheckInDate = DateTime.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter Check-Out Date (yyyy-mm-dd): ");
            rb.CheckOutDate = DateTime.Parse(Console.ReadLine() ?? "");

            rb.ReservationDate = DateTime.Now;

            // 3. Reserve
            string result = app.reserve(rb);
            Console.WriteLine("\nReservation Status: " + result);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
