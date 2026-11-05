using Domain.Entities;

namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExists(string employeeNumber);
    Task<List<Employee>> GetAllWithTitleAsync(string title);
}
