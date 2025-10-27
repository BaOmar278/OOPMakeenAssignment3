using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.TicketSystem
{
    public class Ticket
    {
        public string EventName { get; set; }
        public string SeatNumber { get; set; }

        public TicketType ticketType { get; set; }

        public Ticket(string eventName, string seatNumber, TicketType ticketType)
        {
            EventName = eventName;
            SeatNumber = seatNumber;
            this.ticketType = ticketType;
        }
        public override string ToString()
        {
            return $"Event: {EventName}, Seat: {SeatNumber}, Type: {ticketType}";
        }

        }
}
