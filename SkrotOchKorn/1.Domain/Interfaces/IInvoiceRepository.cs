using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<bool> InvoiceNumberExists(string invoiceNumber);
}
