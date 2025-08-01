using Microsoft.EntityFrameworkCore;
using CatFactsApi.Models;

namespace CatFactsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<HistoryEntry> HistoryEntries { get; set; }
}
