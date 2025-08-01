using System.Net.Http.Json;
using CatFactsApi.Models;

namespace CatFactsApi.Services;

public class GifService : IGifService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "voaNIOg1u7ONPbckzWK71C48YqCOkhVP";

    public GifService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetGifUrlAsync(string query)
    {
        var url = $"https://api.giphy.com/v1/gifs/search?api_key={ApiKey}&q={query}&limit=10";
    var response = await _httpClient.GetFromJsonAsync<GiphyResponse>(url);

    var gifs = response?.Data;
    if (gifs == null || gifs.Count == 0)
        return null;

    var random = new Random();
    var randomGif = gifs[random.Next(gifs.Count)];

    return randomGif.Images?.Original?.Url;
    }
}
