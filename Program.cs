using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using TheSevens.Components;
using TheSevens.Data;

// Load variables from a local .env file if it exists (ignored in production).
if (File.Exists(".env"))
{
    DotNetEnv.Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

// Listen on the port Render provides (falls back to 8080 for local runs).
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Connection comes from DATABASE_URL (.env locally, env variable on Render).
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (databaseUrl == null)
{
    throw new Exception("DATABASE_URL is not set.");
}

// Convert Render's postgres://user:pass@host:port/db URL to Npgsql format.
var uri = new Uri(databaseUrl);
var userParts = uri.UserInfo.Split(':');
var dbPort = uri.Port == -1 ? 5432 : uri.Port;
var connectionString = $"Host={uri.Host};Port={dbPort};Database={uri.AbsolutePath.TrimStart('/')};Username={userParts[0]};Password={userParts[1]};SSL Mode=Require;Trust Server Certificate=true";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<UserAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<UserAuthStateProvider>());

var app = builder.Build();

// Create the database and add some starting data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Exercises.Any())
    {
        var pushUps = new Exercise { Name = "Push Ups" };
        var squats = new Exercise { Name = "Squats" };
        var lunges = new Exercise { Name = "Lunges" };
        var pullUps = new Exercise { Name = "Pull Ups" };
        var sitUps = new Exercise { Name = "Sit Ups" };
        db.Exercises.Add(pushUps);
        db.Exercises.Add(squats);
        db.Exercises.Add(lunges);
        db.Exercises.Add(pullUps);
        db.Exercises.Add(sitUps);

        // A sample workout for now (later this belongs to the logged in user)
        db.WorkoutExercises.Add(new WorkoutExercise { Exercise = pushUps, Reps = 15, Sets = 3 });
        db.WorkoutExercises.Add(new WorkoutExercise { Exercise = squats, Reps = 20, Sets = 3 });

        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
