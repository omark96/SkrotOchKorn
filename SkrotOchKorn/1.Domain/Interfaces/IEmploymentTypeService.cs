using Domain.Entities;

namespace Domain.Interfaces;

public interface IEmploymentTypeService
{
    Task<List<EmploymentType>> GetAllAsync();
}
