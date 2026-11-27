using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
    public async Task CreateBookingAsync(Booking booking)
    {
        context.Bookings.Add(booking);

        await context.SaveChangesAsync();
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        return await context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> HasOverlappingBookings(int machineId, DateTime start, DateTime end)
    {
        return await context.Bookings
            .Where(b => b.MachineId == machineId &&
            b.StartTime < end &&
            start < b.EndTime)
            .AnyAsync();
    }
    public async Task<Booking?> GetByIdWithInvoiceAsync(int id)
    {
        return await context.Bookings
            .Include(b => b.Invoice)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Booking>> GetBookingsForEmployeeAsync(int employeeId, DateOnly date)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var nextDayStart = dayStart.AddDays(1);

        return await context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Machine)
            .Where(b => b.Machine.EmployeeId == employeeId &&
                        b.StartTime >= dayStart &&
                        b.StartTime < nextDayStart)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }


    public async Task<List<Booking>> GetCustomerBookingsAsync(int customerId)
    {
        return await context.Bookings
            .Include(b => b.Machine).ThenInclude(m => m.Employee)
            .Include(b => b.Invoice)
            .Include(b => b.Customer)
            .Where(b => b.CustomerId == customerId)
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
    }
}
