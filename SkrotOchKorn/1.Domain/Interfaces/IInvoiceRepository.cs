using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<bool> InvoiceNumberExists(string invoiceNumber);
    Task<Invoice?> GetByIdWithDetailsAsync(int id);
    Task<bool> AddAsync(Invoice invoice);
}
