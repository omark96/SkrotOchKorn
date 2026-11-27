using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public async Task<List<Customer>> GetAllAsync()
    {
        return await customerRepository.GetAllAsync();
    }

    public async Task<string> NewCustomerNumber()
    {
        bool created = false;
        string customerNumber = "";
        while (!created)
        {
            customerNumber = Random.Shared.Next(10000, 99999).ToString();
            created = !(await customerRepository.CustomerNumberExists(customerNumber));

        }
        return customerNumber;
    }

    public async Task<bool> CreateCustomer(string name, string address, string phoneNumber, string email, string userId)
    {
        var customer = new Customer
        {
            Name = name,
            Address = address,
            PhoneNumber = phoneNumber,
            Email = email,
            UserId = userId,
            CustomerNumber = await NewCustomerNumber()
        };

        return await customerRepository.AddCustomer(customer);
    }

    public async Task<Customer?> GetCustomerByApplicationUserIdAsync(string userId)
    {
        return await customerRepository.GetCustomerByApplicationUserIdAsync(userId);
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await customerRepository.GetCustomerByIdAsync(id);
    }

    public async Task <bool> UpdatePhoneNumberAsync(string userId, string phoneNumber)
    {
        var customer = await GetCustomerByApplicationUserIdAsync(userId);
        if (customer is null)
            return false;

        if (customer.PhoneNumber == phoneNumber)
            return true;

        customer.PhoneNumber = phoneNumber;
        return await customerRepository.SaveChangesAsync();
    }

    public async Task<bool> UpdateCustomerAsync(EditCustomerDTO dto)
    {
        var customer = await customerRepository.GetCustomerByIdAsync(dto.Id);
        if (customer is null)
            return false;

        customer.Name = dto.Name;
        customer.Address = dto.Address;
        customer.PhoneNumber = dto.PhoneNumber;

        return await customerRepository.UpdateCustomerAsync(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int customerId)
    {
        var customer = await customerRepository.GetCustomerByIdAsync(customerId);
        if (customer is null)
            return false;

        return await customerRepository.DeleteAsync(customer);
    }
}
