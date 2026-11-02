using System;
using System.Collections.Generic;
using System.Text;

namespace _1.Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BookedPricePerHour { get; set; }

        public int MachineId { get; set; }
        public Machine Machine { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public Invoice Invoice { get; set; }
    }
}
