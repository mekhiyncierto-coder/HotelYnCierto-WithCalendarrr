using System;
using System.Collections.Generic;
using System.Text;

namespace HotelYnCierto
{
    public class Reservation2
    {
        public string GuestName { get; set; }
        public string RoomName { get; set; }
        public int StartDay { get; set; }  // Day of the month check-in occurs (e.g., 14)
        public int Duration { get; set; }  // Number of days they are staying
        public string Status { get; set; }  // "Occupied", "Reserved", or "Maintenance"
    }
}
