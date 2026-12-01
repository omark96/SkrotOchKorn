using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository, IBookingRepository bookingRepository) : IInvoiceService
{
    private const decimal EmployeeFeePerHour = 250m;
    public async Task<string> NewInvoiceNumber()
    {
        bool created = false;
        string invoiceNumber = "";
        while (!created)
        {
            invoiceNumber = Random.Shared.Next(10000, 99999).ToString();
            created = !(await invoiceRepository.InvoiceNumberExists(invoiceNumber));

        }
        return invoiceNumber;
    }

    public async Task<InvoiceDTO?> GetInvoiceWithDetailsAsync(int invoiceId)
    {
        var invoice = await invoiceRepository.GetByIdWithDetailsAsync(invoiceId);
        if (invoice is null)
            return null;

        var booking = invoice.Booking;
        var employee = booking.Machine.Employee;

        return new InvoiceDTO
        {
            InvoiceNumber = invoice.InvoiceNumber,
            CreatedAt = invoice.CreatedAt,
            DueAt = invoice.DueAt,
            CustomerName = invoice.CustomerName,
            CustomerPhoneNumber = invoice.CustomerPhoneNumber,
            CustomerEmail = invoice.CustomerEmail,
            CustomerAddress = invoice.CustomerAddress,
            CustomerNumber = invoice.CustomerNumber,
            MachineName = booking.Machine.Name,
            EmployeeName = employee?.Name ?? "",
            EmployeeNumber = employee?.EmployeeNumber ?? "",
            BookingStartTime = booking.StartTime,
            BookingEndTime = booking.EndTime,
            BookedPricePerHour = booking.BookedPricePerHour,
            EmployeeFeePerHour = EmployeeFeePerHour
        };
    }

    public async Task<Invoice?> CreateInvoiceAsync(int bookingId)
    {
        var booking = await bookingRepository.GetByIdWithInvoiceAsync(bookingId);
        if (booking is null)
            return null;

        if (booking.Invoice is not null)
            return booking.Invoice;

        var invoice = new Invoice
        {
            InvoiceNumber = await NewInvoiceNumber(),
            CreatedAt = DateTime.Now,
            DueAt = booking.StartTime.AddMonths(1),
            BookingId = booking.Id,
            CustomerName = booking.Customer?.Name ?? "",
            CustomerAddress = booking.Customer?.Address ?? "",
            CustomerPhoneNumber = booking.Customer?.PhoneNumber ?? "",
            CustomerEmail = booking.Customer?.Email ?? "",
            CustomerNumber = booking.Customer?.CustomerNumber ?? ""
        };

        var created = await invoiceRepository.AddAsync(invoice);
        return created ? invoice : null;
    }
}
