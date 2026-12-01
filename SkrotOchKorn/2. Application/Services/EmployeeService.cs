using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeService
{
    public async Task<List<Employee>> GetAllWithBookingsAsync()
    {
        return await employeeRepository.GetAllWithBookingsAsync();
    }

    public async Task<List<Employee>> GetAllWithTitleAsync(string title)
    {
        return await employeeRepository.GetAllWithTitleAsync(title);
    }

    public async Task<string> NewEmployeeNumber()
    {
        bool created = false;
        string employeeNumber = "";
        while (!created)
        {
            employeeNumber = Random.Shared.Next(10000, 99999).ToString();
            created = !(await employeeRepository.EmployeeNumberExists(employeeNumber));

        }
        return employeeNumber;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await employeeRepository.GetAllEmployeesAsync();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
    {
        return await employeeRepository.GetEmployeeByIdAsync(employeeId);
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(string userId)
    {
        return await employeeRepository.GetEmployeeByUserIdAsync(userId);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await employeeRepository.EmailExistsAsync(email);
    }

    public async Task<bool> SsnExistsAsync(string ssn)
    {
        return await employeeRepository.SsnExistsAsync(ssn);
    }


    public async Task<bool> CreateEmployeeAsync(CreateEmployeeDto dto)
    {
        if (await employeeRepository.SsnExistsAsync(dto.SSN))
        {
            return false;
        }

        var payrollDetail = new PayrollDetail()
        {
            Salary = dto.Salary,
            BankAccount = dto.BankAccount,
            TaxRate = dto.TaxRate
        };

        var employee = new Employee
        {
            Name = dto.Name,
            SSN = dto.SSN,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            EmploymentDate = dto.EmploymentDate,
            TitleId = dto.TitleId,
            EmploymentTypeId = dto.EmploymentTypeId,
            UserId = dto.UserId,
            PayrollDetail = payrollDetail,
            EmployeeNumber = await NewEmployeeNumber()
        };


        return await employeeRepository.AddEmployeeAsync(employee);

    }

    public async Task<bool> UpdateEmployeeAsync(UpdateEmployeeDto dto)
    {
        var employee = await employeeRepository.GetEmployeeByIdAsync(dto.Id);
        if (employee == null)
        {
            return false;
        }

        if (employee.PayrollDetail is null)
        {
            employee.PayrollDetail = new PayrollDetail()
            {
                EmployeeId = dto.Id
            };
        }

        employee.Name = dto.Name;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.EmploymentDate = dto.EmploymentDate;
        employee.TitleId = dto.TitleId;
        employee.EmploymentTypeId = dto.EmploymentTypeId;
        employee.PayrollDetail.Salary = dto.Salary;
        employee.PayrollDetail.BankAccount = dto.BankAccount;
        employee.PayrollDetail.TaxRate = dto.TaxRate / 100;

        return await employeeRepository.UpdateEmployeeAsync(employee);
    }

    public async Task<bool> DeleteEmployeeAsync(int employeeId)
    {
        return await employeeRepository.DeleteEmployeeAsync(employeeId);
    }

}
