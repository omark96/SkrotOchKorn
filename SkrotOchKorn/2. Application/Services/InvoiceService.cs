using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class InvoiceService(IInvoiceRepository invoiceRepository) : IInvoiceService
{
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
}
