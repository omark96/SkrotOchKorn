namespace Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExists(string employeeNumber);
}
