using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DTOs;

public class MachineCardDTO
{
    public string Name { get; set; } = "";
    public decimal PricePerHour { get; set; }
    public string OperatorName { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}
