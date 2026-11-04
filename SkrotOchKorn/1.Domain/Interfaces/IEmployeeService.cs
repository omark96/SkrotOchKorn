using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IEmployeeService
{
    Task<string> NewEmployeeNumber();
}
