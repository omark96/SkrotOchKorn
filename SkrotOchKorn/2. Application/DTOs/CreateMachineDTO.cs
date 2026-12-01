using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs;

public class CreateMachineDTO
{
    [Required(ErrorMessage = "Machine name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name cannot be less than two characters.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Hourly price is required.")]
    [Range(typeof(decimal), "1", "100000", ErrorMessage = "Hourly price must be between 1-100000.")]
    public decimal PricePerHour { get; set; }

    public string? ImgUrl { get; set; }
    public int? MachineOperatorId { get; set; }
}
