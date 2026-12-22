using JM.UI.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace JM.UI.Client.Services
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;

        public AuthTokenHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Add the bearer token to the request headers
            var token = await _tokenService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            // If we get a 401 (Unauthorized), try to refresh the token
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var refreshSuccessful = await _tokenService.RefreshAccessTokenAsync();

                if (refreshSuccessful)
                {
                    // HttpRequestMessage cannot be sent twice. Clone it for the retry.
                    response.Dispose();
                    var retryRequest = await CloneRequestAsync(request, cancellationToken);
                    retryRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await _tokenService.GetTokenAsync());
                    response = await base.SendAsync(retryRequest, cancellationToken);
                }
            }

            return response;
        }

        private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage source, CancellationToken cancellationToken)
        {
            var clone = new HttpRequestMessage(source.Method, source.RequestUri)
            {
                Version = source.Version,
                VersionPolicy = source.VersionPolicy
            };

            foreach (var header in source.Headers)
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

            if (source.Content != null)
            {
                var body = await source.Content.ReadAsByteArrayAsync(cancellationToken);
                clone.Content = new ByteArrayContent(body);
                foreach (var header in source.Content.Headers)
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }
    }
}