using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class MachineService(IMachineRepository machineRepository, IEmployeeRepository employeeRepository) : IMachineService
{
    public decimal CalculateTotalPrice(Machine machine, DateTime start, DateTime end)
    {
        int timeBooked = end.Hour - start.Hour;
        return timeBooked * machine.PricePerHour;
    }

    public async Task<List<Machine>> GetAllAsync()
    {
        return await machineRepository.GetAllAsync();
    }

    public async Task<MachineCardDTO?> GetMachineCardById(int id)
    {
        var machine = await machineRepository.GetByIdAsync(id);

        if (machine == null)
        {
            return null;
        }

        var dto = new MachineCardDTO()
        {
            Id = machine.Id,
            Name = machine.Name,
            PricePerHour = machine.PricePerHour,
            OperatorName = machine.Employee?.Name ?? "",
            ImageUrl = machine.ImageUrl ?? "/images/machines/Default.webp"
        };

        return dto;
    }

    public async Task<List<Machine>> GetAllWithBookingsAndCustomersAsync()
    {
        return await machineRepository.GetAllWithDetailsAsync();
    }

    public async Task<List<MachineHoursMachineDTO>> GetAllMachineDataAsync(DateTime startDate, DateTime endDate)
    {
        var machines = await machineRepository.GetAllWithDetailsAsync();

        List<MachineHoursMachineDTO> machineDTOs = [];

        foreach (var machine in machines)
        {
            MachineHoursMachineDTO machineDto = new();

            foreach (var booking in machine.Bookings)
            {
                MachineHoursCustomerDTO customerDto = new()
                {
                    Id = booking.Customer?.Id ?? 0,
                    Name = booking.Customer?.Name ?? "Deleted customer"
                };

                MachineHoursBookingDTO bookingDto = new()
                {
                    Id = booking.Id,
                    Customer = customerDto,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    BookedPricePerHour = booking.BookedPricePerHour,
                    InvoiceId = booking.Invoice.Id
                };

                if (booking.StartTime.Date >= startDate.Date && booking.StartTime.Date <= endDate.Date)
                {
                    machineDto.Bookings.Add(bookingDto);

                }

            }
            machineDto.Id = machine.Id;
            machineDto.Name = machine.Name;
            machineDto.PricePerHour = machine.PricePerHour;
            machineDTOs.Add(machineDto);

        }

        return machineDTOs;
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

            var machineDto = new BookingGridMachineDTO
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


                var slot = new BookingGridSlotDTO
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

    public async Task<Machine?> GetByIdAsync(int id)
    {
        return await machineRepository.GetByIdAsync(id);
    }

    public async Task<Machine?> CreateMachineAsync(CreateMachineDTO machineDto)
    {
        var newMachine = new Machine()
        {
            Name = machineDto.Name,
            PricePerHour = machineDto.PricePerHour,
            ImageUrl = machineDto.ImgUrl,
            EmployeeId = machineDto.MachineOperatorId,

        };

        return await machineRepository.CreateAsync(newMachine);
    }

    public async Task<Machine?> GetByIdWithBookingAndCustomersAsync(int id)
    {
        return await machineRepository.GetByIdWithDetailsAsync(id);
    }

    public async Task<bool> UpdateAsync(EditMachineDTO machineDTO)
    {
        var machine = await machineRepository.GetByIdAsync(machineDTO.Id);
        if (machine is null)
        {
            return false;
        }

        machine.Name = machineDTO.Name;
        machine.PricePerHour = machineDTO.PricePerHour;
        machine.ImageUrl = machineDTO.ImgUrl;
        machine.EmployeeId = machineDTO.MachineOperatorId;

        return await machineRepository.UpdateAsync(machine);
    }

    public async Task<MachineHoursMachineDTO> GetMachineDataAsync(int id, DateTime startDate, DateTime endDate)
    {
        var machine = await machineRepository.GetByIdWithDetailsAsync(id);

        MachineHoursMachineDTO machineDto = new();

        foreach (var booking in machine.Bookings)
        {
            MachineHoursCustomerDTO customerDto = new()
            {
                Id = booking.Customer?.Id ?? 0,
                Name = booking.Customer?.Name ?? "Deleted customer"
            };

            MachineHoursBookingDTO bookingDto = new()
            {
                Id = booking.Id,
                Customer = customerDto,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                BookedPricePerHour = booking.BookedPricePerHour,
                InvoiceId = booking.Invoice.Id
            };

            if (booking.StartTime.Date >= startDate.Date && booking.StartTime.Date <= endDate.Date)
            {
                machineDto.Bookings.Add(bookingDto);
            }
        }
        machineDto.Id = machine.Id;
        machineDto.Name = machine.Name;
        machineDto.PricePerHour = machine.PricePerHour;

        return machineDto;
    }
}
