using Domain.Entities;

namespace Domain.Interfaces;

public interface ITitleRepository
{
    Task<List<Title>> GetAllAsync();
}
