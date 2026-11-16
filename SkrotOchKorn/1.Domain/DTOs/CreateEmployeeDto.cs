using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs
{
    public class CreateEmployeeDto
    {
        public string Name { get; set; } = "";
        public string SSN { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public DateTime EmploymentDate { get; set; }
        public int TitleId { get; set; }
        public int EmploymentTypeId { get; set; }
        public string UserId { get; set; } = "";
    }
}
