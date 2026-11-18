using Domain.DTOs;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateAsync(CreateBookingDTO createBookingDTO);
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<List<Booking>> GetCustomerBookingsAsync(int customerId);
}
