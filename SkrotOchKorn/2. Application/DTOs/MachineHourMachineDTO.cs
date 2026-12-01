namespace Application.DTOs;

public class MachineHoursMachineDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal PricePerHour { get; set; }
    public List<MachineHoursBookingDTO> Bookings { get; set; } = new();

}
