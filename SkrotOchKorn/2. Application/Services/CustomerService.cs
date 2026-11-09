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

        customerRepository.AddCustomer(customer);
        return await customerRepository.SaveChangesAsync();
    }
}
