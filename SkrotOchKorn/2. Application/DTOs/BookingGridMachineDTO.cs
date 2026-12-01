namespace Application.DTOs;

public class BookingGridMachineDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<BookingGridSlotDTO> Slots { get; set; } = [];
}
