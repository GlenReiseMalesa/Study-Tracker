using Microsoft.EntityFrameworkCore;
using SqliteWasmHelper;
using Study_Tracker_BlazorApp.Data;

namespace Study_Tracker_BlazorApp.Services;

public class DatabaseService
{
    private readonly ISqliteWasmDbContextFactory<AppDbContext> _dbContextFactory;

    public DatabaseService(ISqliteWasmDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    // Restores the saved database, or creates the tables on a first visit.
    public async Task InitializeDatabaseAsync()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        await context.Database.EnsureCreatedAsync();
    }
}
