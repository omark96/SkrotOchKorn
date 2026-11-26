using Domain.Entities;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IBookingRepository
{
    Task CreateBookingAsync(Booking booking);
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<bool> HasOverlappingBookings(int machineId, DateTime start, DateTime end);
    Task<Booking?> GetByIdWithInvoiceAsync(int id);
    Task<List<Booking>> GetBookingsForEmployeeAsync(int employeeId, DateOnly date);
    Task<List<Booking>> GetCustomerBookingsAsync(int customerId);
    Task DeleteAsync(Booking booking);
}
