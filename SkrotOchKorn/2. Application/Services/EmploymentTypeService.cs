using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class EmploymentTypeService(IEmploymentTypeRepository employmentTypeRepository) : IEmploymentTypeService
{
    public async Task<List<EmploymentType>> GetAllAsync()
    {
        return await employmentTypeRepository.GetAllAsync();
    }
}
