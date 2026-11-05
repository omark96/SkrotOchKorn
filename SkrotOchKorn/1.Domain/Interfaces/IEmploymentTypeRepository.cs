using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IEmploymentTypeRepository
{
    Task<List<EmploymentType>> GetAllAsync();
}
