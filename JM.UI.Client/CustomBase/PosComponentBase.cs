using JM.UI.Client.Services;
using JM.UI.Entities.Services;
using JM.UI.Entities.ViewModel;
using JM.UI.Service.StoreAccess;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using Radzen;

namespace JM.UIWeb.CustomBase
{
    public class PosComponentBase : ComponentBase
    {
        [Inject] public INavigationGuardService NavigationGuard { get; set; }
        [Inject] public ITokenProvider TokenProvider { get; set; }
        [Inject] public ITokenService TokenService { get; set; } = default!; // ✅ Add this
        [Inject]
        protected HttpClient httpClient { get; set; }
        [Inject] public TooltipService TooltipService { get; set; } = default!;
        [Inject] public NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        protected ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        protected ProtectedLocalStorage _localStorage { get; set; }

        [Inject]
        protected NotificationService notificationService { get; set; }


        [Inject]
        protected DialogService dialogService { get; set; }


        [Inject]
        IConfiguration configuration { get; set; }

        [Inject]
        protected IJSRuntime jsRuntimes { get; set; }

        [Inject]
        protected IStoreAccessService StoreAccess { get; set; } = default!;

        public LoggedInfo loggedInfos { get; set; }

        /// <summary>
        /// Applies the branch access rule using the ids saved at sign-in:
        /// a member of a system group (GroupsRole.IsSystem = 1) may pick any
        /// branch, everyone else is pinned to their own store.
        /// </summary>
        protected async Task<StoreAccessResult> ResolveStoreAccessAsync()
        {
            int userId = 0, storeId = 0;
            try
            {
                var u = await _localStorage.GetAsync<string>("UserId");
                int.TryParse(u.Value, out userId);
                var s = await _localStorage.GetAsync<string>("StoreId");
                int.TryParse(s.Value, out storeId);
            }
            catch { /* no browser storage (prerender): fail closed below */ }

            return await StoreAccess.ResolveAsync(userId, storeId);
        }
    }
}