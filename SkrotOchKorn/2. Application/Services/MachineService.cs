using Domain.Entities;
using Domain.Interfaces;
using Domain.ViewModels;

namespace Application.Services;

public class MachineService(IMachineRepository machineRepository) : IMachineService
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await machineRepository.GetAllAsync();
    }

    public async Task<Machine?> GetByIdAsync(int id)
    {
        return await machineRepository.GetByIdAsync(id);
    }

    public async Task<List<BookingGridMachineVM>> GetDailyBookingsAsync(DateOnly selectedDate)
    {
        int openTime = 8;
        int closeTime = 17;
        var machines = await machineRepository
            .GetDailyBookingsAsync(selectedDate);

        List<BookingGridMachineVM> machineDTOs = [];

        foreach (var machine in machines)
        {
            List<BookingGridSlotVM> slots = [];

            var machineDto = new BookingGridMachineVM
            {
                Id = machine.Id,
                Name = machine.Name,
            };

            for (int time = openTime; time < closeTime; time++)
            {
                DateTime date = selectedDate.ToDateTime(new TimeOnly(time, 0));
                var booking = machine.Bookings
                    .Where(b => date >= b.StartTime && date < b.EndTime)
                    .FirstOrDefault();


                var slot = new BookingGridSlotVM
                {
                    StartTime = date,
                    EndTime = date.AddHours(1),
                    Booked = booking is not null,
                    Machine = machineDto
                };
                slots.Add(slot);
            }

            machineDto.Slots = slots;

            machineDTOs.Add(machineDto);
        }

        return machineDTOs;
    }
}
