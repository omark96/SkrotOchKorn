using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateAsync(CreateBookingDTO createBookingDTO);
    Task<List<Booking>> GetBookingsForEmployeeAsync(int employeeId, DateOnly date);
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<List<Booking>> GetCustomerBookingsAsync(int customerId);
    Task<bool> CancelBookingAsync(int bookingId, int customerId);
}
