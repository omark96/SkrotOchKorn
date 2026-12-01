namespace Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BookedPricePerHour { get; set; }

        public string Address { get; set; } = "";

        public int MachineId { get; set; }
        public Machine Machine { get; set; } = default!;

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public Invoice Invoice { get; set; } = default!;
    }
}
