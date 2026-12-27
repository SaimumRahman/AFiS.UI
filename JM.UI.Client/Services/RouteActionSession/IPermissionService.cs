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
        /// <summary>Approve a Return/Exchange without a PIN (manager).</summary>
        public const string Override = "OVERRIDE";
        /// <summary>Reprint an invoice including its Return/Exchange PIN.</summary>
        public const string ReprintPin = "REPRINT_PIN";
        /// <summary>View and reset an invoice Return/Exchange PIN (Customer-wise Sales Report).</summary>
        public const string ResetPin = "RESET_PIN";
    }

    public interface IPermissionService
    {
        Task<bool> CanAccessRoute(string route);
        Task<bool> CanPerformAction(string route, string action);
        Task<bool> IsAdminAsync();
        Task RefreshAsync();
    }
}
