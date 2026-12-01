using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<string> NewCustomerNumber();

    Task<bool> CreateCustomer(string name, string address, string phoneNumber, string email, string userId);
    Task<Customer?> GetCustomerByApplicationUserIdAsync(string userId);
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<bool> UpdatePhoneNumberAsync(string userId, string phoneNumber);
    Task<bool> UpdateCustomerAsync(EditCustomerDTO dto);
    Task<bool> DeleteCustomerAsync(int customerId);
}
