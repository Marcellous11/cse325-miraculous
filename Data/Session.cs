namespace TheSevens.Data;

public class Session {

    public int Id {get;set;}
    public int UserId {get;set;}
    public DateTime StartTime {get;set;}
    public DateTime EndTime {get;set;}
    public List <Workout> Workouts {get;set;} = new();
}