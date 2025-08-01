using System.Net.Http.Json;
using CatFactsApi.Models;

namespace CatFactsApi.Services;

public class FactService : IFactService
{
    private readonly HttpClient _httpClient;

    public FactService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetRandomFactAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<FactResult>("https://catfact.ninja/fact");
        return result?.Fact;
    }
}
