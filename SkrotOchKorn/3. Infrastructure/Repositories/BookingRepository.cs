using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
    public async Task CreateBookingAsync(Booking booking)
    {
        context.Bookings.Add(booking);

        await context.SaveChangesAsync();
    }

    public async Task<bool> HasOverlappingBookings(int machineId, DateTime start, DateTime end)
    {
        return await context.Bookings
            .Where(b => b.MachineId == machineId &&
            b.StartTime < end &&
            start < b.EndTime)
            .AnyAsync();
    }
}
