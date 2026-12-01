using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime DueAt { get; set; }

        public string CustomerName { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
        public string CustomerPhoneNumber { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerNumber { get; set; } = "";

        public int BookingId { get; set; }
        public Booking Booking { get; set; } = default!;
    }
}
