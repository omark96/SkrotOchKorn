using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;

public interface IInvoiceService
{
    Task<string> NewInvoiceNumber();
    Task<InvoiceDTO?> GetInvoiceWithDetailsAsync(int invoiceId);
    Task<Invoice?> CreateInvoiceAsync(int bookingId);
}
