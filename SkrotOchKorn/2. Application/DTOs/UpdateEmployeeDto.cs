using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class UpdateEmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public DateTime EmploymentDate { get; set; }
        public int TitleId { get; set; }
        public int EmploymentTypeId { get; set; }
        public decimal Salary { get; set; }
        public string BankAccount { get; set; } = "";
        public decimal TaxRate { get; set; }
    }
}
