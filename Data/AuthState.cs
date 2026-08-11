namespace TheSevens.Data;

public class AuthState
{
    public User? User { get; set; }
    public bool IsLoggedIn => User is not null;
}
