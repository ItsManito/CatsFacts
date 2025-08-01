using Microsoft.AspNetCore.Mvc;
using CatFactsApi.Services;
using CatFactsApi.Repositories;
using CatFactsApi.Models;

namespace CatFactsApi.Controllers;

[ApiController]
[Route("api")]
public class FactController : ControllerBase
{
    private readonly IFactService _factService;
    private readonly IGifService _gifService;
    private readonly IHistoryService _historyService;

    public FactController(IFactService factService, IGifService gifService, IHistoryService historyService)
    {
        _factService = factService;
        _gifService = gifService;
        _historyService = historyService;

    }

    [HttpGet("fact")]
    public async Task<IActionResult> GetFact()
    {
        var fact = await _factService.GetRandomFactAsync();
        return Ok(new { fact });
    }

    [HttpGet("gif")]
    public async Task<IActionResult> GetGif([FromQuery] string query)
    {
        var gifUrl = await _gifService.GetGifUrlAsync(query);
        return Ok(new { gifUrl });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search()
    {
        // Obtener el dato aleatorio
        var fact = await _factService.GetRandomFactAsync();

        // Tomar las 3 primeras palabras del fact
        var words = fact.Split(' ')
                        .Where(w => !string.IsNullOrWhiteSpace(w))
                        .Take(3);
        var query = string.Join(' ', words);

        // Buscar el gif
        var gifUrl = await _gifService.GetGifUrlAsync(query);

        // Guardar en la base de datos
        var entry = new HistoryEntry
        {
            Date = DateTime.Now,
            CatFact = fact,
            Query = query,
            GifUrl = gifUrl
        };

        await _historyService.AddEntryAsync(fact, query, gifUrl);

        // Retornar todo al frontend
        return Ok(new
        {
            fact,
            query,
            gifUrl
        });
    }
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _historyService.GetHistoryAsync();
        return Ok(history);
    }

}
