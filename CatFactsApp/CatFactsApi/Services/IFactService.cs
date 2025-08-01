namespace CatFactsApi.Services;

public interface IFactService
{
    Task<string> GetRandomFactAsync();
}
