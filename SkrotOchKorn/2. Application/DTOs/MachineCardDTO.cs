namespace Application.DTOs;

public class MachineCardDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal PricePerHour { get; set; }
    public string OperatorName { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}
