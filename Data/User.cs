namespace TheSevens.Data;

public class User 
{
    public int Id {get;set;}
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email {get;set;} = string.Empty;
    public string PasswordHash {get;set;} = string.Empty; 
    public List<Session> Sessions {get;set;} = new();
}