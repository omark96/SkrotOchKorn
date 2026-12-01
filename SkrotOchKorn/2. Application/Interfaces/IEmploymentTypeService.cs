using Domain.Entities;

namespace Application.Interfaces;

public interface IEmploymentTypeService
{
    Task<List<EmploymentType>> GetAllAsync();
}
