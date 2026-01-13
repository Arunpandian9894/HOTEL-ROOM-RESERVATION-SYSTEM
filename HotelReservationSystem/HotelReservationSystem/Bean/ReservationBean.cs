using System;

namespace Com.Wipro.HotelReservation.Bean
{
    public class ReservationBean
    {
        public int ReservationID { get; set; }
        public string RoomID { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime ReservationDate { get; set; }
    }
}
