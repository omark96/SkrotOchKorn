using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class EditMachineDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Machine name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name cannot be less than two characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hourly price is required.")]
    [Range(1, 100000, ErrorMessage = "Hourly price cannot be a negative number.")]
    public decimal PricePerHour { get; set; }

    public string? ImgUrl { get; set; }

    public int? MachineOperatorId { get; set; }
}
