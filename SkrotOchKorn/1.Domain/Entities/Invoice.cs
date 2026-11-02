using System;
using System.Collections.Generic;
using System.Text;

namespace _1.Domain.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime DueAt { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}
