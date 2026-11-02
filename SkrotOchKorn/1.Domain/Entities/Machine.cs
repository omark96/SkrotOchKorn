using System;
using System.Collections.Generic;
using System.Text;

namespace _1.Domain.Entities
{
    public class Machine
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal PricePerHour { get; set; }

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; } = null!;

        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
