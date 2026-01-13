using System;

namespace Com.Wipro.HotelReservation.Util
{
    public class RoomAlreadyReservedException : Exception
    {
        public override string ToString()
        {
            return "ROOM ALREADY RESERVED";
        }
    }
}
