using Domain.DTOs;
using Domain.Entities;
using Domain.ViewModels;

namespace Domain.Interfaces;

public interface IMachineService
{
    Task<List<BookingGridMachineVM>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<List<MachineHoursMachineDTO>> GetAllMachineDataAsync(DateTime startDate, DateTime endDate);
    Task<List<Machine>> GetAllWithBookingsAndCustomersAsync();
    Task<Machine?> GetByIdAsync(int id);
    Task<Machine?> GetByIdWithBookingAndCustomersAsync(int id);
    Task UpdateAsync(string name, decimal pph, int id);
}
