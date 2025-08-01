namespace CatFactsApi.Models;

public class HistoryEntry
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string CatFact { get; set; }
    public string Query { get; set; }
    public string GifUrl { get; set; }
}
