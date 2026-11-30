using Domain.DTOs;
using Domain.Entities;
using Domain.ViewModels;

namespace Domain.Interfaces;

public interface IMachineService
{
    Task<Machine?> CreateMachineAsync(CreateMachineDTO machineDto);
    Task<List<BookingGridMachineVM>> GetDailyBookingsAsync(DateOnly selectedDate);
    Task<List<Machine>> GetAllAsync();
    Task<List<MachineHoursMachineDTO>> GetAllMachineDataAsync(DateTime startDate, DateTime endDate);
    Task<MachineHoursMachineDTO> GetMachineDataAsync(int id, DateTime startDate, DateTime endDate);
    Task<List<Machine>> GetAllWithBookingsAndCustomersAsync();
    Task<Machine?> GetByIdAsync(int id);
    decimal CalculateTotalPrice(Machine machine, DateTime start, DateTime end);
    Task<Machine?> GetByIdWithBookingAndCustomersAsync(int id);
    Task<bool> UpdateAsync(EditMachineDTO machineDTO);
    Task<MachineCardDTO?> GetMachineCardById(int id);
}
