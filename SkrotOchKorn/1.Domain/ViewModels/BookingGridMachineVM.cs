namespace Domain.ViewModels;

public class BookingGridMachineVM
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<BookingGridSlotVM> Slots { get; set; } = [];
}
