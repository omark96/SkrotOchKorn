namespace Domain.DTOs;

public class BookingGridSlotDTO
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool Booked { get; set; }
}
