namespace CatFactsApi.Services;

public interface IGifService
{
    Task<string> GetGifUrlAsync(string query);
}
