using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class PayrollDetail
{
    public int Id { get; set; }
    public decimal Salary { get; set; }
    public string BankAccount { get; set; } = "";
    public decimal TaxRate { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

}
