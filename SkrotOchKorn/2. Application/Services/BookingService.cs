using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Application.Services;

public class BookingService(IBookingRepository bookingRepository, IMachineRepository machineRepository, IInvoiceService invoiceService) : IBookingService
{
    public async Task<Booking> CreateAsync(CreateBookingDTO createBookingDTO)
    {
        var error = await ValidateBookingAsync(createBookingDTO);
        if (error is not null)
        {
            throw new ValidationException(error);
        }

        Machine? machine = await machineRepository.GetByIdAsync(createBookingDTO.MachineId);

        if (machine is null)
        {
            throw new ValidationException("No machine found");
        }

        Booking booking = new()
        {
            CustomerId = createBookingDTO.CustomerId,
            MachineId = machine.Id,
            StartTime = createBookingDTO.Start,
            EndTime = createBookingDTO.End,
            BookedPricePerHour = machine.PricePerHour,
            Address = createBookingDTO.Address
        };

        await bookingRepository.CreateBookingAsync(booking);

        var invoice = await invoiceService.CreateInvoiceAsync(booking.Id);
        if (invoice is not null)
        {
            booking.Invoice = invoice;
        }

        return booking;
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        return await bookingRepository.GetBookingByIdAsync(id);
    }

    private async Task<string?> ValidateBookingAsync(CreateBookingDTO createBookingDTO)
    {
        if (createBookingDTO.Start < DateTime.Now)
        {
            return "Booking date must be in the future";
        }

        if (createBookingDTO.Start > createBookingDTO.End)
        {
            return "Start time must be before the end time.";
        }

        if (await bookingRepository.HasOverlappingBookings(createBookingDTO.MachineId, createBookingDTO.Start, createBookingDTO.End))
        {
            return "The machine is already booked during that time.";
        }

        return null;
    }

    public async Task<List<Booking>> GetBookingsForEmployeeAsync(int employeeId, DateOnly date)
    {
        return await bookingRepository.GetBookingsForEmployeeAsync(employeeId, date);
    }

    public async Task<List<Booking>> GetCustomerBookingsAsync(int customerId) => await bookingRepository.GetCustomerBookingsAsync(customerId);

    public async Task<bool> CancelBookingAsync(int bookingId, int customerId)
    {
        var booking = await bookingRepository.GetBookingByIdAsync(bookingId);
        if (booking is null)
            return false;

        if (booking.CustomerId != customerId)
            return false;

        if (booking.StartTime <= DateTime.Now)
            return false;

        await bookingRepository.DeleteAsync(booking);
        return true;
    }
}
