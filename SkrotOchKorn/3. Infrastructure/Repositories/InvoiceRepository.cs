using Domain.Entities;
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
        return await context.Invoices.AnyAsync(i => i.InvoiceNumber == invoiceNumber);
    }

    public async Task<Invoice?> GetByIdWithDetailsAsync(int id)
    {
        return await context.Invoices
            .Include(i => i.Booking).ThenInclude(b => b.Customer)
            .Include(i => i.Booking).ThenInclude(b => b.Machine).ThenInclude(m => m.Employee)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<bool> AddAsync(Invoice invoice)
    {
        context.Invoices.Add(invoice);
        return await SaveChangesAsync();
    }

    private async Task<bool> SaveChangesAsync()
    {
        try
        {
            return await context.SaveChangesAsync() > 0;
        }
        catch(DbUpdateException ex)
        {
            foreach(var entry in ex.Entries)
            {
                entry.State = EntityState.Detached;
            }
            return false;
        }
    }
}
