using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MachineRepository(ApplicationDbContext context) : IMachineRepository
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await context.Machines.ToListAsync();
    }

    public async Task<Machine?> GetByIdAsync(int id)
    {
        return await context.Machines.FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Machine>> GetDailyBookingsAsync(DateOnly selectedDate)
    {
        var dailyBookings = await context.Machines
            .Include(m => m.Bookings.Where(b => DateOnly.FromDateTime(b.StartTime) == selectedDate))
            .ToListAsync();

        return dailyBookings;
    }
}
