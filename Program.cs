using Microsoft.EntityFrameworkCore;
using TheSevens.Components;
using TheSevens.Data;

// Load variables from a local .env file if it exists.
// The .env file should not be uploaded to GitHub.
if (File.Exists(".env"))
{
    DotNetEnv.Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

// Listen on the port provided by Render.
// Use port 8080 when running locally.
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

builder.WebHost.UseUrls(
    $"http://0.0.0.0:{port}");

// Add Razor components and interactive server support.
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Read the PostgreSQL connection from DATABASE_URL.
var databaseUrl =
    Environment.GetEnvironmentVariable("DATABASE_URL");

if (string.IsNullOrWhiteSpace(databaseUrl))
{
    throw new Exception(
        "DATABASE_URL is not set. " +
        "Add it to your local .env file or Render environment variables.");
}

// Convert Render's PostgreSQL URL:
//
// postgres://user:password@host:port/database
//
// into an Npgsql connection string.
var uri = new Uri(databaseUrl);

var userParts = uri.UserInfo.Split(
    ':',
    2);

if (userParts.Length != 2)
{
    throw new Exception(
        "DATABASE_URL does not contain a valid username and password.");
}

var username =
    Uri.UnescapeDataString(userParts[0]);

var password =
    Uri.UnescapeDataString(userParts[1]);

var databaseName =
    uri.AbsolutePath.TrimStart('/');

var databasePort =
    uri.Port == -1
        ? 5432
        : uri.Port;

var connectionString =
    $"Host={uri.Host};" +
    $"Port={databasePort};" +
    $"Database={databaseName};" +
    $"Username={username};" +
    $"Password={password};" +
    "SSL Mode=Require;" +
    "Trust Server Certificate=true";

// Register the PostgreSQL database context.
builder.Services.AddDbContext<AppDbContext>(
    options =>
        options.UseNpgsql(connectionString));

var app = builder.Build();

// Apply database migrations and add sample workouts.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    // Apply all available migrations.
    db.Database.Migrate();

    var sampleWorkouts = new List<Workout>
    {
        new()
        {
            Name = "Push Ups",
            Module = "Upper Body",
            DurationMinutes = 10,
            CaloriesBurned = 80
        },
        new()
        {
            Name = "Squats",
            Module = "Lower Body",
            DurationMinutes = 15,
            CaloriesBurned = 120
        },
        new()
        {
            Name = "Sit Ups",
            Module = "Core",
            DurationMinutes = 12,
            CaloriesBurned = 90
        },
        new()
        {
            Name = "Pull Ups",
            Module = "Upper Body",
            DurationMinutes = 10,
            CaloriesBurned = 100
        },
        new()
        {
            Name = "Bicep Curls",
            Module = "Upper Body",
            DurationMinutes = 15,
            CaloriesBurned = 110
        },
        new()
        {
            Name = "Lunges",
            Module = "Lower Body",
            DurationMinutes = 15,
            CaloriesBurned = 130
        },
        new()
        {
            Name = "Running",
            Module = "Cardio",
            DurationMinutes = 30,
            CaloriesBurned = 320
        },
        new()
        {
            Name = "Plank",
            Module = "Core",
            DurationMinutes = 5,
            CaloriesBurned = 45
        },
        new()
        {
            Name = "Jumping Jacks",
            Module = "Cardio",
            DurationMinutes = 10,
            CaloriesBurned = 100
        },
        new()
        {
            Name = "Stretching",
            Module = "Flexibility",
            DurationMinutes = 15,
            CaloriesBurned = 50
        }
    };

    foreach (var sampleWorkout in sampleWorkouts)
    {
        var existingWorkout =
            db.Workouts.FirstOrDefault(
                workout =>
                    workout.Name ==
                    sampleWorkout.Name);

        if (existingWorkout is null)
        {
            // Add the workout when it does not exist.
            db.Workouts.Add(sampleWorkout);
        }
        else
        {
            // Update its details when it already exists.
            existingWorkout.Module =
                sampleWorkout.Module;

            existingWorkout.DurationMinutes =
                sampleWorkout.DurationMinutes;

            existingWorkout.CaloriesBurned =
                sampleWorkout.CaloriesBurned;
        }
    }

    db.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
