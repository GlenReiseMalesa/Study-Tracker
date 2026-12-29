using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;
using SqliteWasmHelper;
using Study_Tracker_BlazorApp;
using Study_Tracker_BlazorApp.Data;
using Study_Tracker_BlazorApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Logging.SetMinimumLevel(LogLevel.Warning);

// SqliteWasmHelper restores the database from the browser's Cache Storage
// on first use and backs it up again after every SaveChanges.
builder.Services.AddSqliteWasmDbContextFactory<AppDbContext>(
    opts => opts.UseSqlite("Data Source=app.db"));
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<CountdownService>();

await builder.Build().RunAsync();
