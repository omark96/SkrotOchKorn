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
}
