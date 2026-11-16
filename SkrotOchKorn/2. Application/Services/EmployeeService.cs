using Domain.DTOs;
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

    public async Task<bool> EmailExistsAsync(string email, int excludeEmployeeId = 0)
    {
        return await employeeRepository.EmailExistsAsync(email, excludeEmployeeId);
    }

    public async Task<bool> SsnExistsAsync(string ssn, int excludeEmployeeId = 0)
    {
        return await employeeRepository.SsnExistsAsync(ssn, excludeEmployeeId);
    }


    public async Task<bool> CreateEmployeeAsync(CreateEmployeeDto dto)
    {
        if(await employeeRepository.SsnExistsAsync(dto.SSN))
        {
            return false;
        }

        var payrollDetail = new PayrollDetail()
        {
            Salary = dto.Salaray,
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
        if (await employeeRepository.SsnExistsAsync(dto.SSN, dto.Id))
        {
            return false;
        }

        var employee = await employeeRepository.GetEmployeeByIdAsync(dto.Id);
        if(employee == null)
        {
            return false;
        }

        employee.Name = dto.Name;
        employee.SSN = dto.SSN;
        employee.Email = dto.Email;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.EmploymentDate = dto.EmploymentDate;
        employee.TitleId = dto.TitleId;
        employee.EmploymentTypeId = dto.EmploymentTypeId;

        return await employeeRepository.UpdateEmployeeAsync(employee);

    }

    public async Task<bool> DeleteEmployeeAsync(int employeeId)
    {
        return await employeeRepository.DeleteEmployeeAsync(employeeId);
    }

}
