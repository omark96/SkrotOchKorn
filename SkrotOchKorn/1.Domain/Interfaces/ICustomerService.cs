using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<string> NewCustomerNumber();

    Task<bool> CreateCustomer(string name, string address, string phoneNumber, string email, string userId);
}
