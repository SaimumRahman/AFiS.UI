using JM.UI.Entities.Model.Users;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Newtonsoft.Json;
using System.Security.Claims;

namespace JM.UI.Client.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedLocalStorage _localStorage; // Changed to LocalStorage
        private readonly ITokenService _tokenService;
        private ClaimsPrincipal _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
        // Circuit-scoped cache (T4.1b): avoid re-reading the token blob on every
        // GetAuthenticationStateAsync call. Invalidated on login/logout/refresh.
        private DateTime _cacheExpiresAt = DateTime.MinValue;
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

        public CustomAuthenticationStateProvider(
            ProtectedLocalStorage localStorage, // Changed to LocalStorage
            ITokenService tokenService)
        {
            _localStorage = localStorage;
            _tokenService = tokenService;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // T4.1b: circuit-scoped cache (30s). Invalidated on login/logout/refresh.
            if (DateTime.UtcNow < _cacheExpiresAt)
            {
                return new AuthenticationState(_cachedPrincipal);
            }

            try
            {
                Console.WriteLine("🔍 Checking authentication state...");

                // Check if token exists in local storage (shared across tabs)
                var tokenResult = await _localStorage.GetAsync<string>("Credentials");

                if (!tokenResult.Success || string.IsNullOrEmpty(tokenResult.Value))
                {
                    Console.WriteLine("❌ No token found - User not authenticated");
                    _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
                    _cacheExpiresAt = DateTime.UtcNow.Add(CacheTtl);
                return new AuthenticationState(_cachedPrincipal);
                }

                var token = tokenResult.Value;
                Console.WriteLine($"✅ Token found: {token.Substring(0, Math.Min(20, token.Length))}...");

                // Validate token is not expired
                var isValid = await _tokenService.ValidateTokenAsync(token);

                if (!isValid)
                {
                    Console.WriteLine("❌ Token invalid or expired - attempting refresh");

                    // Attempt to refresh the access token
                    var refreshSuccessful = await _tokenService.RefreshAccessTokenAsync();

                    if (refreshSuccessful)
                    {
                        _cacheExpiresAt = DateTime.MinValue; // invalidate so we re-validate with the new token
                        Console.WriteLine("✅ Token refreshed successfully - revalidating");
                        // Re-read the (new) token from local storage
                        var newTokenResult = await _localStorage.GetAsync<string>("Credentials");
                        if (!newTokenResult.Success || string.IsNullOrEmpty(newTokenResult.Value))
                        {
                            Console.WriteLine("❌ No token found after refresh - clearing session");
                            await ClearSessionAsync();
                            _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
                            _cacheExpiresAt = DateTime.UtcNow.Add(CacheTtl);
                return new AuthenticationState(_cachedPrincipal);
                        }

                        token = newTokenResult.Value;
                        isValid = await _tokenService.ValidateTokenAsync(token);
                    }

                    if (!isValid)
                    {
                        Console.WriteLine("❌ Refresh failed or token still invalid - clearing session");
                        await ClearSessionAsync();
                        _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
                        _cacheExpiresAt = DateTime.UtcNow.Add(CacheTtl);
                return new AuthenticationState(_cachedPrincipal);
                    }
                }

                // Get user info from local storage
                var userIdResult = await _localStorage.GetAsync<string>("UserId");
                var claims = new List<Claim>();
                if (userIdResult.Success && !string.IsNullOrEmpty(userIdResult.Value))
                {
                    claims.Add(new Claim("UserId", userIdResult.Value));
                    Console.WriteLine($"✅ User authenticated (UserId: {userIdResult.Value})");
                }
                else
                {
                    Console.WriteLine("⚠️ Token found but UserId missing - User still authenticated");
                }

                // T3.1: an empty claim set must NOT report IsAuthenticated == true.
                var identity = claims.Count > 0
                    ? new ClaimsIdentity(claims, "JwtAuth")
                    : new ClaimsIdentity();
                _cachedPrincipal = new ClaimsPrincipal(identity);

                _cacheExpiresAt = DateTime.UtcNow.Add(CacheTtl);
                return new AuthenticationState(_cachedPrincipal);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Auth state error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
                _cacheExpiresAt = DateTime.UtcNow.Add(CacheTtl);
                return new AuthenticationState(_cachedPrincipal);
            }
        }

        public void NotifyUserAuthentication()
        {
            _cacheExpiresAt = DateTime.MinValue; // invalidate
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void NotifyUserLogout()
        {
            _cachedPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
            _cacheExpiresAt = DateTime.MinValue; // invalidate
            var authState = Task.FromResult(new AuthenticationState(_cachedPrincipal));
            NotifyAuthenticationStateChanged(authState);
        }

        private async Task ClearSessionAsync()
        {
            await _localStorage.DeleteAsync("Credentials");
            await _localStorage.DeleteAsync("UserId");
            await _localStorage.DeleteAsync("UserInfo");
            await _localStorage.DeleteAsync("CompanyId");
        }
    }
}