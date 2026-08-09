namespace TheSevens.Data;

public class Workout
{
    public int Id { get; set; }
    public int SessionId {get;set;}
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Reps { get; set; }
    public int Sets { get; set; }
}
