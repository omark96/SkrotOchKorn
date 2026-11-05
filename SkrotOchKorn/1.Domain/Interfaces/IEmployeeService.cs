using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllWithTitleAsync(string title);
    Task<string> NewEmployeeNumber();
}
