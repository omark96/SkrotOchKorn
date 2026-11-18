using Domain.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IEmployeeService
{
    Task<bool> CreateEmployeeAsync(CreateEmployeeDto dto);
    Task<List<Employee>> GetAllWithBookingsAsync();
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<Employee>> GetAllWithTitleAsync(string title);
    Task<Employee?> GetEmployeeByIdAsync(int employeeId);
    Task<string> NewEmployeeNumber();
    Task<bool> UpdateEmployeeAsync(UpdateEmployeeDto dto);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> SsnExistsAsync(string ssn);
    Task<bool> DeleteEmployeeAsync(int employeeId);
    Task<Employee?> GetEmployeeByUserIdAsync(string userId);
}
