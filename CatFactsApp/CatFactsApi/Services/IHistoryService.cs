using CatFactsApi.Models;

namespace CatFactsApi.Services;

public interface IHistoryService
{
    Task AddEntryAsync(string fact, string query, string gifUrl);
    Task<List<HistoryEntry>> GetHistoryAsync();
}
