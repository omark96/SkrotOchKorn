using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<string> NewCustomerNumber();
}
