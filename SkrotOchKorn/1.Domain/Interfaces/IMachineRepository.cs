using Domain.Entities;

namespace Domain.Interfaces;

public interface IMachineRepository
{
    Task<List<Machine>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<List<Machine>> GetAllWithBookingsAndCustomersAsync();
    Task<Machine?> GetByIdAsync(int id);
    Task<Machine?> GetByIdWithBookingAndCustomersAsync(int id);
    Task<bool> UpdateAsync(Machine machine);
    Task<Machine?> CreateAsync(Machine newMachine);
}
