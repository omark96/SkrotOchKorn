using Domain.Entities;

namespace Domain.Interfaces;

public interface ITitleService
{
    Task<List<Title>> GetAllAsync();
}
