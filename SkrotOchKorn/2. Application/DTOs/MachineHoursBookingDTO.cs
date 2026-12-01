namespace Application.DTOs;

public class MachineHoursBookingDTO
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime EndTime { get; set; }
    public decimal BookedPricePerHour { get; set; }
    public MachineHoursCustomerDTO Customer { get; set; } = default!;
    public int InvoiceId { get; set; }
}
