using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class TitleService(ITitleRepository titleRepository) : ITitleService
{
    public async Task<List<Title>> GetAllAsync()
    {
        return await titleRepository.GetAllAsync();
    }
}
