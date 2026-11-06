using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class MachineService(IMachineRepository machineRepository) : IMachineService
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await machineRepository.GetAllAsync();
    }
    public async Task<List<BookingGridMachineDTO>> GetDailyBookingsAsync(DateOnly selectedDate)
    {
        int openTime = 8;
        int closeTime = 17;
        var machines = await machineRepository
            .GetDailyBookingsAsync(selectedDate);

        List<BookingGridMachineDTO> machineDTOs = [];

        foreach (var machine in machines)
        {
            List<BookingGridSlotDTO> slots = [];

            for (int time = openTime; time < closeTime; time++)
            {
                DateTime date = selectedDate.ToDateTime(new TimeOnly(time, 0));
                var booking = machine.Bookings
                    .Where(b => date >= b.StartTime && date < b.EndTime)
                    .FirstOrDefault();

                var slot = new BookingGridSlotDTO
                {
                    StartTime = date,
                    EndTime = date.AddHours(1),
                    Booked = booking is not null
                };
                slots.Add(slot);
            }

            var machineDto = new BookingGridMachineDTO
            {
                Id = machine.Id,
                Name = machine.Name,
                Slots = slots
            };

            machineDTOs.Add(machineDto);
        }

        return machineDTOs;
    }
}
