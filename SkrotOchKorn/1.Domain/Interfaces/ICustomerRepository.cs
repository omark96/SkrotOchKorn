using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface ICustomerRepository
{
    Task<bool> CustomerNumberExists(string customerNumber);
    Task<List<Customer>> GetAllAsync();
}
