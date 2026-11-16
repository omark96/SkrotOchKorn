using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string SSN { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public DateTime EmploymentDate { get; set; }
        public string EmployeeNumber { get; set; } = "";

        public string UserId { get; set; }


        public int TitleId { get; set; }
        public Title Title { get; set; }

        public int EmploymentTypeId { get; set; }
        public EmploymentType EmploymentType { get; set; }

        public PayrollDetail PayrollDetail { get; set; }

        public Machine? Machine { get; set; } = null!;
    }
}
