using Domain.Interfaces;

namespace Application.Services;

public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeService
{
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
}
