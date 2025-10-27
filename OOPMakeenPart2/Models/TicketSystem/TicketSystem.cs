using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.TicketSystem
{
    public class TicketSystem
    {
        private List<Ticket> tickets= new List<Ticket>();
        public void AddTicket(Ticket ticket)
        {
            tickets.Add(ticket);
        }
        public Ticket this[string seatNumber]
        {
            get
            {
               foreach(var ticket in tickets)
                {
                    if(ticket.SeatNumber == seatNumber)
                    {
                        return ticket;
                    }break;
                }
                return null;
            }
        }

        public void CountTicketsByType()
        {
            int vipCount = 0;
            int regularCount = 0;
            int backstageCount = 0;
            foreach (var ticket in tickets)
            {
                if (ticket.ticketType == TicketType.VIP)
                {
                    vipCount++;
                }
                else if (ticket.ticketType == TicketType.Regular)
                {
                    regularCount++;
                }
                else if (ticket.ticketType == TicketType.Backstage)
                {
                    backstageCount++;
                }
            }
            Console.WriteLine($"VIP Tickets: {vipCount}");
            Console.WriteLine($"Regular Tickets: {regularCount}");
            Console.WriteLine($"Backstage Tickets: {backstageCount}");
        }


    }
}
