using Domain.Entities;

namespace Application.Interfaces;

public interface ITitleService
{
    Task<List<Title>> GetAllAsync();
}
