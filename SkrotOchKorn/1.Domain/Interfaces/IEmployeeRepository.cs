using Domain.Entities;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExists(string employeeNumber);
    Task<List<Employee>> GetAllWithBookingsAsync();
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<Employee>> GetAllWithTitleAsync(string title);
    Task<Employee?> GetEmployeeByIdAsync(int employeeId);
    Task<Employee?> GetEmployeeByUserIdAsync(string userId);
    Task<bool> AddEmployeeAsync(Employee employee);
    Task<bool> SsnExistsAsync(string ssn);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int employeeId);
}
