using Domain.Entities;

namespace Domain.Interfaces;

public interface IBookingRepository
{
    Task CreateBookingAsync(Booking booking);
    Task<bool> HasOverlappingBookings(int machineId, DateTime start, DateTime end);
}
