using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class InvoiceDTO
    {
        public string InvoiceNumber { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime DueAt { get; set; }

        public string CustomerName { get; set; } = "";
        public string CustomerPhoneNumber { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
        public string CustomerNumber { get; set; } = "";

        public string MachineName { get; set; } = "";

        public string EmployeeName { get; set; } = "";
        public string EmployeeNumber { get; set; } = "";

        public DateTime BookingStartTime { get; set; }
        public DateTime BookingEndTime { get; set; }
        public decimal BookedPricePerHour { get; set; }


        public decimal EmployeeFeePerHour { get; set; }
        public bool HasEmployee => !string.IsNullOrEmpty(EmployeeNumber);
        public decimal Hours => (decimal)(BookingEndTime - BookingStartTime).TotalHours;
        public decimal MachineCost => Hours * BookedPricePerHour;
        public decimal EmployeeCost => HasEmployee ? Hours * EmployeeFeePerHour : 0;
        public decimal Total => MachineCost + EmployeeCost;
    }
}
