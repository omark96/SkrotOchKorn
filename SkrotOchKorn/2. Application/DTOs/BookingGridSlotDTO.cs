namespace Application.DTOs;

public class BookingGridSlotDTO
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool Booked { get; set; }
    public BookingGridMachineDTO Machine { get; set; } = default!;
}
