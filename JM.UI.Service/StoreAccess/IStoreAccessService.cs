using JM.UI.Entities.Model.Stores;

namespace JM.UI.Service.StoreAccess
{
    /// <summary>
    /// One rule for every store / branch selector in the UI:
    /// a member of a system group (GroupsRole.IsSystem = 1) may pick any branch,
    /// everyone else is pinned to the store they are signed in to.
    /// </summary>
    public interface IStoreAccessService
    {
        /// <summary>
        /// Resolves the branches the user may select. <paramref name="userStoreId"/>
        /// is the StoreId saved at sign-in.
        /// </summary>
        Task<StoreAccessResult> ResolveAsync(int userId, int userStoreId);
    }

    /// <summary>Result of the branch access rule, ready for a dropdown.</summary>
    public sealed class StoreAccessResult
    {
        public bool CanSelectAnyStore { get; init; }
        public int UserStoreId { get; init; }
        public IReadOnlyList<StoreDTO> AllStores { get; init; } = Array.Empty<StoreDTO>();

        public StoreDTO? UserStore => AllStores.FirstOrDefault(s => s.Id == UserStoreId);

        /// <summary>What the "From"/single-store dropdown may list.</summary>
        public IReadOnlyList<StoreDTO> AccessibleStores =>
            CanSelectAnyStore
                ? AllStores
                : AllStores.Where(s => s.Id == UserStoreId).ToList();

        /// <summary>Destination list of a From/To pair: every branch except the From one.</summary>
        public IReadOnlyList<StoreDTO> ToStores(int? fromStoreId) =>
            AllStores.Where(s => s.Id != fromStoreId).ToList();
    }
}
