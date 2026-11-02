using System;
using System.Collections.Generic;
using System.Text;

namespace _1.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string CustomerNumber { get; set; } = "";

        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public List<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
