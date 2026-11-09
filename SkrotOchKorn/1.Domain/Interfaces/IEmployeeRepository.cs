using Domain.Entities;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExists(string employeeNumber);
    Task<List<Employee>> GetAllWithBookingsAsync();
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<Employee>> GetAllWithTitleAsync(string title);
    Task<Employee?> GetEmployeeByIdAsync(int employeeId);
}
