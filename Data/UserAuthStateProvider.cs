using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace TheSevens.Data;

public class UserAuthStateProvider(ProtectedLocalStorage storage) : AuthenticationStateProvider
{
    private const string StorageKey = "userSession";
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private sealed record Session(string Email, string FirstName, string LastName);

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var stored = await storage.GetAsync<Session>(StorageKey);
            if (!stored.Success || stored.Value is null)
                return Anonymous;

            return new AuthenticationState(BuildPrincipal(stored.Value));
        }
        catch (InvalidOperationException)
        {
            return Anonymous; // prerendering — can't touch browser storage yet
        }
    }

    public async Task SignInAsync(User user)
    {
        var session = new Session(user.Email, user.FirstName, user.LastName);
        await storage.SetAsync(StorageKey, session);
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(BuildPrincipal(session))));
    }

    public async Task SignOutAsync()
    {
        await storage.DeleteAsync(StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static ClaimsPrincipal BuildPrincipal(Session s) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, $"{s.FirstName} {s.LastName}".Trim()),
            new Claim(ClaimTypes.Email, s.Email),
            new Claim(ClaimTypes.GivenName, s.FirstName),
            new Claim(ClaimTypes.Surname, s.LastName),
        ], "Custom"));
}