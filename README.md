# Study Tracker

Plan what to study and tick it off. There is no login: tasks are saved in your browser.

Built with Blazor WebAssembly (.NET 8), Entity Framework Core and SQLite. The database runs in the browser and [SqliteWasmHelper](https://github.com/JeremyLikness/SqliteWasmHelper) keeps a copy in Cache Storage, so clearing site data deletes the tasks.

```
Study Tracker BlazorApp/
├── Models/TaskItem.cs             # A study task
├── Data/AppDbContext.cs           # Database connection
├── Services/DatabaseService.cs    # Restores or creates the database
├── Services/TaskService.cs        # Create, read, update, delete
├── Components/TaskDetails.razor   # Subject, time, priority and notes of a task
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

The app is static files, served by Cloudflare Workers. GitHub Actions builds every commit and publishes `master` to Cloudflare (`.github/workflows/deploy.yml`). It needs two repository secrets, under Settings → Secrets and variables → Actions:

- `CLOUDFLARE_API_TOKEN`: a token made from Cloudflare's "Edit Cloudflare Workers" template
- `CLOUDFLARE_ACCOUNT_ID`: shown on the Workers & Pages page in the Cloudflare dashboard

To deploy by hand instead, with Node.js installed:

```sh
dotnet publish "Study Tracker BlazorApp/Study Tracker BlazorApp.csproj" -c Release -o dist
npx wrangler deploy
```
