using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs;

public class CreateBookingDTO
{
    public int CustomerId { get; set; }
    public int MachineId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    [Required]
    public string Address { get; set; } = "";
}
