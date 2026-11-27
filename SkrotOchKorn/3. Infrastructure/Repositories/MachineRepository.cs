using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MachineRepository(ApplicationDbContext context) : IMachineRepository
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await context.Machines
            .Include(m => m.Employee)
            .ToListAsync();
    }

    public async Task<Machine?> GetByIdAsync(int id)
    {
        return await context.Machines.FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Machine>> GetAllWithBookingsAndCustomersAsync()
    {
        return await context.Machines
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Customer)
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<Machine?> GetByIdWithBookingAndCustomersAsync(int id)
    {
        var machine = await context.Machines
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Customer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (machine == null)
        {
            return null;
        }

        return machine;
    }

    public async Task<List<Machine>> GetDailyBookingsAsync(DateOnly selectedDate)
    {
        var dailyBookings = await context.Machines
            .Include(m => m.Bookings.Where(b => DateOnly.FromDateTime(b.StartTime) == selectedDate))
            .ToListAsync();

        return dailyBookings;
    }

    public async Task UpdateAsync(string name, decimal pph, int id)
    {
        var machine = await GetByIdAsync(id);

        if (machine != null)
        {
            machine.Name = name;
            machine.PricePerHour = pph;

            await context.SaveChangesAsync();
        }

    }

    public async Task<Machine?> CreateAsync(Machine newMachine)
    {
        try
        {
           await context.Machines.AddAsync(newMachine);
           await context.SaveChangesAsync();
           return newMachine;
        }
        catch
        {
            return null;
        }
    }
}
