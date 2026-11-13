using Domain.Entities;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExists(string employeeNumber);
    Task<List<Employee>> GetAllWithBookingsAsync();
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<Employee>> GetAllWithTitleAsync(string title);
    Task<Employee?> GetEmployeeByIdAsync(int employeeId);

    Task<bool> AddEmployeeAsync(Employee employee);
    Task<bool> SsnExistsAsync(string ssn, int excludeEmployeeId = 0);
    Task<bool> EmailExistsAsync(string email, int excludeEmployeeId = 0);
    Task<bool> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int employeeId);
}
