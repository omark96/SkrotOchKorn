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
        return await context.Machines.Include(m => m.Employee)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Machine>> GetAllWithDetailsAsync()
    {

        return await context.Machines
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Customer)
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Invoice)
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<Machine?> GetByIdWithDetailsAsync(int id)
    {
        var machine = await context.Machines
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Customer)
            .Include(m => m.Bookings)
                .ThenInclude(b => b.Invoice)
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

    public async Task<bool> UpdateAsync(Machine machine)
    {
        try
        {
            context.Update(machine);
            await context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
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
