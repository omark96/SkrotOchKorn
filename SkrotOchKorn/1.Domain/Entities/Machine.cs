using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Machine
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal PricePerHour { get; set; }
        public string? ImageUrl { get; set; } = null;

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; } = null!;

        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
