# Study Tracker

Plan what to study and tick it off. There is no login: tasks are saved in your browser.

Built with Blazor WebAssembly (.NET 8), Entity Framework Core and SQLite. The database runs in the browser and [SqliteWasmHelper](https://github.com/JeremyLikness/SqliteWasmHelper) keeps a copy in Cache Storage, so clearing site data deletes the tasks.

```
Study Tracker BlazorApp/
├── Models/TaskItem.cs             # A study task
├── Data/AppDbContext.cs           # Database connection
├── Services/DatabaseService.cs    # Restores or creates the database
├── Services/TaskService.cs        # Create, read, update, delete
├── Services/CountdownService.cs   # Study countdowns, kept in local storage
├── Components/TaskDetails.razor   # Subject, time, priority and notes of a task
├── Components/TaskCountdown.razor # Countdown clock and its buttons
├── Pages/Home.razor               # Study plan (/)
├── Pages/Forms.razor              # Organize tasks (/forms)
└── wwwroot/css/app.css            # All styles
wrangler.jsonc                     # Cloudflare settings
```

## Run it locally

You need the .NET 8 SDK. SQLite also needs the WebAssembly tools, installed once:

```sh
dotnet workload install wasm-tools
dotnet run --project "Study Tracker BlazorApp/Study Tracker BlazorApp.csproj"
```

## Deploy to Cloudflare

The app is static files, served by Cloudflare Workers. Cloudflare is connected to this repository and deploys every commit to `master`.

To set that up, open Workers & Pages in the Cloudflare dashboard, choose to import an existing Git repository, and pick this one. Name the Worker `study-tracker`, leave the build command empty and keep `npx wrangler deploy` as the deploy command. Wrangler runs `build.sh`, which installs .NET if needed and builds the app.
