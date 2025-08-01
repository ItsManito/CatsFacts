using CatFactsApi.Models;

namespace CatFactsApi.Repositories;

public interface IHistoryRepository
{
    Task AddAsync(HistoryEntry entry);
    Task<List<HistoryEntry>> GetAllAsync();
}
