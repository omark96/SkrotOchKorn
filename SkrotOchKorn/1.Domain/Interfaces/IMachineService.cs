using Domain.Entities;
using Domain.ViewModels;

namespace Domain.Interfaces;

public interface IMachineService
{
    Task<List<BookingGridMachineVM>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<Machine?> GetByIdAsync(int id);
}
