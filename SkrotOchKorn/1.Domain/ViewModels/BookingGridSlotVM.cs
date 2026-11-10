namespace Domain.ViewModels;

public class BookingGridSlotVM
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool Booked { get; set; }
    public BookingGridMachineVM Machine { get; set; }
}
