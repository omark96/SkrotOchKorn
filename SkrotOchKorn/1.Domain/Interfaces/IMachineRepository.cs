using Domain.Entities;

namespace Domain.Interfaces;

public interface IMachineRepository
{
    Task<List<Machine>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<Machine?> GetByIdAsync(int id);
}
