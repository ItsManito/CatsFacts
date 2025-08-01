using CatFactsApi.Data;
using CatFactsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CatFactsApi.Repositories;

public class HistoryRepository : IHistoryRepository
{
    private readonly AppDbContext _context;

    public HistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(HistoryEntry entry)
    {
        _context.HistoryEntries.Add(entry);
        await _context.SaveChangesAsync();
    }

    public async Task<List<HistoryEntry>> GetAllAsync()
    {
        return await _context.HistoryEntries
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }
}
