namespace TheSevens.Data;

// A single workout, such as "Push Ups"
public class Workout
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Module { get; set; } = string.Empty;

    // Duration
    public int DurationMinutes { get; set; }

    // Calories burned
    public int CaloriesBurned { get; set; }
}