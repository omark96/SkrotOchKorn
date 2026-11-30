using Domain.Entities;

namespace Domain.Interfaces;

public interface IMachineRepository
{
    Task<List<Machine>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<List<Machine>> GetAllWithDetailsAsync();
    Task<Machine?> GetByIdAsync(int id);
    Task<Machine?> GetByIdWithDetailsAsync(int id);
    Task<bool> UpdateAsync(Machine machine);
    Task<Machine?> CreateAsync(Machine newMachine);
}
