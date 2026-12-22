using JM.UI.Entities.Model.GroupRoutePermission;
using JM.UI.Service.UnitOfWork;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace JM.UI.Client.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly ProtectedLocalStorage _localStorage;
        private readonly IServiceUnitOfWork _serviceUnitOfWork;
        // T4.2: single-flight + circuit-scoped cache. Login writes "Permissions" to
        // ProtectedLocalStorage, so both CanAccessRoute and CanPerformAction read from it
        // (the old CanPerformAction read ProtectedSessionStorage and was always false).
        private Task<HashSet<string>>? _routeLoad;
        private Task<Dictionary<string, HashSet<string>>>? _actionLoad;
        private HashSet<string>? _lastKnownRoutes;
        private Dictionary<string, HashSet<string>>? _lastKnownActions;
        private bool? _isAdmin;

        public PermissionService(ProtectedLocalStorage localStorage, IServiceUnitOfWork serviceUnitOfWork)
        {
            _localStorage = localStorage;
            _serviceUnitOfWork = serviceUnitOfWork;
        }

        /// <summary>
        /// "Admin" = member of any group with GroupsRole.IsSystem = 1 - the same
        /// rule the API uses. Admins bypass action checks; a failure is never
        /// treated as admin (fail closed).
        /// </summary>
        public async Task<bool> IsAdminAsync()
        {
            if (_isAdmin.HasValue) return _isAdmin.Value;
            try
            {
                var userIdResult = await _localStorage.GetAsync<string>("UserId");
                var userId = int.TryParse(userIdResult.Value, out var id) ? id : 0;
                _isAdmin = userId > 0
                    && await _serviceUnitOfWork.UserGroupService.GetSystemGroupCountByUserId(userId) > 0;
            }
            catch
            {
                _isAdmin = false;
            }
            return _isAdmin.Value;
        }

        /// <summary>Drops the cached permission sets (call after a group's permissions change).</summary>
        public Task RefreshAsync()
        {
            _routeLoad = null;
            _actionLoad = null;
            _lastKnownRoutes = null;
            _lastKnownActions = null;
            _isAdmin = null;
            return Task.CompletedTask;
        }

        // Circuit-scoped route set. Empty set (not null) on failure = fail closed.
        private async Task<HashSet<string>> LoadRoutesAsync()
        {
            if (_routeLoad != null) return await _routeLoad;
            _routeLoad = LoadRoutesCoreAsync();
            try { return await _routeLoad; }
            catch { _routeLoad = null; throw; }
        }

        private async Task<HashSet<string>> LoadRoutesCoreAsync()
        {
            try
            {
                var storageResult = await _localStorage.GetAsync<string>("Permissions");
                if (string.IsNullOrWhiteSpace(storageResult.Value))
                {
                    // Fail closed: no permissions -> empty set (never the full tree).
                    return _lastKnownRoutes ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                }
                var permissions = JsonConvert.DeserializeObject<List<GroupRoutePermissionModelDTO>>(storageResult.Value);
                if (permissions == null)
                {
                    return _lastKnownRoutes ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                }
                var set = new HashSet<string>(permissions.Select(p => p.Route), StringComparer.OrdinalIgnoreCase);
                _lastKnownRoutes = set;
                return set;
            }
            catch
            {
                // D12: last-known-good, else empty. Never fall back to the full tree.
                return _lastKnownRoutes ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private async Task<Dictionary<string, HashSet<string>>> LoadActionsAsync()
        {
            if (_actionLoad != null) return await _actionLoad;
            _actionLoad = LoadActionsCoreAsync();
            try { return await _actionLoad; }
            catch { _actionLoad = null; throw; }
        }

        private async Task<Dictionary<string, HashSet<string>>> LoadActionsCoreAsync()
        {
            try
            {
                var storageResult = await _localStorage.GetAsync<string>("Permissions");
                if (string.IsNullOrWhiteSpace(storageResult.Value))
                {
                    return _lastKnownActions ?? new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                }
                var permissions = JsonConvert.DeserializeObject<List<GroupRoutePermissionModelDTO>>(storageResult.Value);
                if (permissions == null)
                {
                    return _lastKnownActions ?? new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                }
                var map = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in permissions)
                {
                    if (string.IsNullOrWhiteSpace(p.Route)) continue;
                    if (!map.TryGetValue(p.Route, out var actions))
                    {
                        actions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        map[p.Route] = actions;
                    }
                    if (!string.IsNullOrWhiteSpace(p.Action))
                        actions.Add(p.Action);
                }
                _lastKnownActions = map;
                return map;
            }
            catch
            {
                return _lastKnownActions ?? new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            }
        }

        public async Task<bool> CanAccessRoute(string route)
        {
            if (string.IsNullOrWhiteSpace(route)) return false;
            var routes = await LoadRoutesAsync();
            return routes.Contains(route);
        }

        public async Task<bool> CanPerformAction(string route, string action)
        {
            if (string.IsNullOrWhiteSpace(route) || string.IsNullOrWhiteSpace(action)) return false;
            if (await IsAdminAsync()) return true;
            var map = await LoadActionsAsync();
            if (!map.TryGetValue(route, out var actions)) return false;
            return actions.Contains(action);
        }

        // Exposed helpers for the menu/guard to reuse the cached set without re-reading.
        public async Task<HashSet<string>> GetPermittedRoutesAsync() => await LoadRoutesAsync();
    }
}