namespace TheSevens.Data;

public class ExerciseLog
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Reps { get; set; }
    public int Sets { get; set; }
    public DateTime Date { get; set; }
}
