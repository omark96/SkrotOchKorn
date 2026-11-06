using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class InvoiceRepository(ApplicationDbContext context) : IInvoiceRepository
{
    public async Task<bool> InvoiceNumberExists(string invoiceNumber)
    {
        return await context.Invoices
            .Select(e => e.InvoiceNumber == invoiceNumber)
            .AnyAsync();
    }
}
