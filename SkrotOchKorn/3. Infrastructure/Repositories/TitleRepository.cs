using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TitleRepository(ApplicationDbContext context) : ITitleRepository
{
    public async Task<List<Title>> GetAllAsync()
    {
        return await context.Titles.ToListAsync();
    }
}
