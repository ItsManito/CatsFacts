using CatFactsApi.Models;
using CatFactsApi.Repositories;

namespace CatFactsApi.Services;

public class HistoryService : IHistoryService
{
    private readonly IHistoryRepository _repository;

    public HistoryService(IHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task AddEntryAsync(string fact, string query, string gifUrl)
    {
        var entry = new HistoryEntry
        {
            Date = DateTime.Now,
            CatFact = fact,
            Query = query,
            GifUrl = gifUrl
        };

        await _repository.AddAsync(entry);
    }

    public async Task<List<HistoryEntry>> GetHistoryAsync()
    {
        return await _repository.GetAllAsync();
    }
}
