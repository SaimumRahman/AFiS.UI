using JM.UI.DataService.DAL.UnitOfWork;
using JM.UI.Entities.Model.Stores;

namespace JM.UI.Service.StoreAccess
{
    /// <summary>
    /// Single implementation of the branch access rule. Pages call this instead of
    /// re-implementing the GroupsRole.IsSystem check (and instead of the legacy
    /// UserId == 1 bypass, which no longer grants access by itself).
    /// </summary>
    public class StoreAccessService : IStoreAccessService
    {
        private readonly IRepositoryUnitOfWork _repositoryUnitOfWork;

        public StoreAccessService(IRepositoryUnitOfWork repositoryUnitOfWork)
            => _repositoryUnitOfWork = repositoryUnitOfWork;

        public async Task<StoreAccessResult> ResolveAsync(int userId, int userStoreId)
        {
            var stores = (await _repositoryUnitOfWork.StoreRepository.GetStores()
                          ?? Enumerable.Empty<StoreDTO>())
                .Where(s => s != null)
                .OrderBy(s => s.Name)
                .ToList();

            // "Admin" = member of any group flagged IsSystem. The same rule the
            // API uses, so the UI and the server agree on who may switch branches.
            bool canSelectAnyStore = userId > 0
                && await _repositoryUnitOfWork.UserGroupRepository
                        .GetSystemGroupCountByUserId(userId) > 0;

            return new StoreAccessResult
            {
                CanSelectAnyStore = canSelectAnyStore,
                UserStoreId = userStoreId,
                AllStores = stores
            };
        }
    }
}
