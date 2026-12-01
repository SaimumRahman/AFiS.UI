using JM.UI.Entities.Services;

namespace JM.UI.Client.Services
{
    public class CircuitTokenProvider : ITokenProvider
    {
        private readonly CircuitHandlerService _circuitHandler;

        public CircuitTokenProvider(CircuitHandlerService circuitHandler)
        {
            _circuitHandler = circuitHandler;
        }

        public string GetToken()
        {
            // NOTE: this method is called synchronously from BaseRepository
            // (GetAuthenticatedClient) on the Blazor circuit dispatcher thread.
            // It MUST NOT block on JS interop: a blocking ProtectedLocalStorage
            // read here deadlocks the whole circuit (the interop continuation can
            // never run on the thread that is blocked). The token is seeded into
            // _circuitHandler.Token by TokenService.InitializeTokenAsync / SetToken
            // (async paths), and the async fallback lives in TokenService.GetTokenAsync,
            // which AuthTokenHandler uses to attach the bearer header.
            var token = _circuitHandler.Token;

            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("⚠️ CircuitTokenProvider: Token is NULL or empty");
                Console.WriteLine($"Circuit ID: {_circuitHandler.CircuitId}");
            }

            return token ?? string.Empty;
        }

        public void SetToken(string token)
        {
            _circuitHandler.Token = token;
            Console.WriteLine($"💾 CircuitTokenProvider: Token set: {token.Substring(0, Math.Min(20, token.Length))}...");
            Console.WriteLine($"Circuit ID: {_circuitHandler.CircuitId}");
        }

        public void ClearToken()
        {
            _circuitHandler.Token = string.Empty;
            Console.WriteLine("🗑️ CircuitTokenProvider: Token cleared");
        }
    }
}
