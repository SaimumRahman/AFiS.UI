using JM.UI.DataService.DAL.Designs;
using JM.UI.DataService.DAL.Groups;
using JM.UI.DataService.DAL.StockAudit;
using JM.UI.DataService.DAL.Stores;
using JM.UI.DataService.DAL.SubGroups;
using JM.UI.Entities.Model.Designs;
using JM.UI.Entities.Model.Groups;
using JM.UI.Entities.Model.StockAudit;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Model.SubGroups;
using JM.UIWeb.CustomBase;
using Radzen;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JM.UI.Client.Pages.Stock;

public partial class StockAuditComponent : PosComponentBase
{
    [Inject] public IStockAuditRepository Repo { get; set; } = default!;
    [Inject] public IStoreRepository StoreRepository { get; set; } = default!;
    [Inject] public IGroupRepository GroupRepository { get; set; } = default!;
    [Inject] public ISubGroupRepository SubGroupRepository { get; set; } = default!;
    [Inject] public IDesignRepository DesignRepository { get; set; } = default!;
    [CascadingParameter] private Task<AuthenticationState> AuthStateTask { get; set; } = default!;

    protected string Screen { get; set; } = "list";
    protected string StatusFilter { get; set; } = "All";
    protected List<SaAuditHeaderModel> Audits { get; set; } = new();
    protected List<SaAuditHeaderModel> ScopeHistory { get; set; } = new();
    protected List<SaAuditLogModel> Logs { get; set; } = new();
    protected SaAuditDetailModel? Detail { get; set; }
    protected bool IsBlind { get; set; } = true;
    protected int? SelectedStoreId { get; set; }
    protected int? ScopeGroup { get; set; }
    protected int? ScopeProduct { get; set; }
    protected int? ScopeSub { get; set; }
    protected bool IsLoading { get; set; }
    protected bool CanSelectAnyStore { get; set; } = true;

    public sealed class LookupOption { public int Id { get; set; } public string Name { get; set; } = ""; }

    protected List<LookupOption> StoreOptions { get; set; } = new();
    protected List<LookupOption> GroupOptions { get; set; } = new();
    protected List<LookupOption> ProductOptions { get; set; } = new();
    protected List<LookupOption> SubOptions { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await TokenService.InitializeTokenAsync();
        var access = await ResolveStoreAccessAsync();
        CanSelectAnyStore = access.CanSelectAnyStore;
        StoreOptions = access.AccessibleStores.Select(s => new LookupOption { Id = s.Id, Name = s.Name }).ToList();
        SelectedStoreId = access.UserStoreId > 0 ? access.UserStoreId : (StoreOptions.FirstOrDefault()?.Id);
        var groups = await GroupRepository.GetGroups();
        GroupOptions = groups.Select(g => new LookupOption { Id = g.Id, Name = g.Name ?? "" }).ToList();
        await LoadList();
        await LoadScopeHistory();
    }

    protected async Task OnGroupChanged(object? value)
    {
        ScopeProduct = null;
        ScopeSub = null;
        ProductOptions = new();
        SubOptions = new();
        if (ScopeGroup.HasValue && ScopeGroup.Value > 0)
        {
            var subs = await SubGroupRepository.LoadSubGroupsByGroup(ScopeGroup.Value) ?? new List<SubGroupModelDTO>();
            ProductOptions = subs.Select(s => new LookupOption { Id = s.Id, Name = s.Name ?? "" }).ToList();
        }
        await LoadScopeHistory();
    }

    protected async Task OnProductChanged(object? value)
    {
        ScopeSub = null;
        SubOptions = new();
        if (ScopeProduct.HasValue && ScopeProduct.Value > 0)
        {
            var designs = await DesignRepository.LoadDesignsBySubGroup(ScopeProduct.Value) ?? new List<DesignModelDTO>();
            SubOptions = designs.Select(d => new LookupOption { Id = d.Id, Name = d.Name ?? "" }).ToList();
        }
        await LoadScopeHistory();
    }

    protected async Task LoadList()
    {
        IsLoading = true;
        Audits = await Repo.GetListAsync(SelectedStoreId, StatusFilter);
        IsLoading = false;
    }

    protected async Task LoadScopeHistory()
    {
        ScopeHistory = await Repo.GetHistoryAsync(SelectedStoreId, ScopeGroup, ScopeProduct, ScopeSub);
    }

    protected async Task StartNew()
    {
        var id = await Repo.StartAsync(SelectedStoreId ?? 0, ScopeGroup, ScopeProduct, ScopeSub);
        if (id > 0) { await OpenAudit(id, true); }
        else { notificationService.Notify(NotificationSeverity.Warning, "Cannot start audit", "This scope (or a broader scope covering it) already has an open audit in this branch. Complete or cancel it first."); }
    }

    protected async Task OpenAudit(int id, bool blind)
    {
        IsBlind = blind;
        Detail = await Repo.GetAsync(id, blind);
        Logs = await Repo.GetLogAsync(id);
        Screen = Detail?.Header.Status switch
        {
            "counting" => "count",
            "with_manager" => "mgr",
            "with_director" => "dir",
            _ => "vch"
        };
    }

    protected void RestartForScope()
    {
        if (Detail == null) return;
        SelectedStoreId = Detail.Header.StoreId;
        ScopeGroup = Detail.Header.ScopeGroupId;
        ScopeProduct = Detail.Header.ScopeProductId;
        ScopeSub = Detail.Header.ScopeSubId;
        Screen = "setup";
        _ = LoadScopeHistory();
    }

    protected void BackToList() { Screen = "list"; Detail = null; _ = LoadList(); }

    protected async Task Cancel()
    {
        if (Detail == null) return;
        await Repo.CancelAsync(Detail.Header.AuditId);
        BackToList();
    }

    protected async Task Submit()
    {
        if (Detail == null) return;
        await Repo.SubmitAsync(Detail.Header.AuditId);
        await OpenAudit(Detail.Header.AuditId, false);
    }

    protected async Task RecordCount(int itemId, decimal qty)
    {
        if (Detail == null) return;
        await Repo.RecordCountAsync(Detail.Header.AuditId, itemId, qty, "", 0, null);
        await OpenAudit(Detail.Header.AuditId, true);
    }

    protected async Task ConfirmZero(int itemId)
    {
        if (Detail == null) return;
        await Repo.ConfirmZeroAsync(Detail.Header.AuditId, itemId);
        await OpenAudit(Detail.Header.AuditId, true);
    }

    protected async Task Recount(List<int> ids)
    {
        if (Detail == null) return;
        await Repo.RecountAsync(Detail.Header.AuditId, ids);
        await OpenAudit(Detail.Header.AuditId, true);
    }

    protected async Task ManagerAccept()
    {
        if (Detail == null) return;
        await Repo.ManagerAcceptAsync(Detail.Header.AuditId);
        await OpenAudit(Detail.Header.AuditId, false);
    }

    protected async Task DirectorAccept()
    {
        if (Detail == null) return;
        await Repo.DirectorAcceptAsync(Detail.Header.AuditId);
        await OpenAudit(Detail.Header.AuditId, false);
    }

    protected async Task Reject(string reason)
    {
        if (Detail == null) return;
        await Repo.RejectAsync(Detail.Header.AuditId, reason);
        await OpenAudit(Detail.Header.AuditId, false);
    }
}
