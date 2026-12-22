using System.Threading.Tasks;

namespace JM.UI.Client.Services
{
    /// <summary>Action keys stored in dbo.Actions.</summary>
    public static class PermissionActions
    {
        public const string View = "VIEW";
        public const string Create = "CREATE";
        public const string Edit = "EDIT";
        public const string Delete = "DELETE";
    }

    public interface IPermissionService
    {
        Task<bool> CanAccessRoute(string route);
        Task<bool> CanPerformAction(string route, string action);
        Task<bool> IsAdminAsync();
        Task RefreshAsync();
    }
}
