using JM.UI.DataService.DAL.StockAudit;
using JM.UI.Entities.Model.StockAudit;
using JM.UIWeb.CustomBase;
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
    [CascadingParameter] private Task<AuthenticationState> AuthStateTask { get; set; } = default!;

    protected string Screen { get; set; } = "list";
    protected string StatusFilter { get; set; } = "All";
    protected List<SaAuditHeaderModel> Audits { get; set; } = new();
    protected SaAuditDetailModel? Detail { get; set; }
    protected bool IsBlind { get; set; } = true;
    protected int? SelectedStoreId { get; set; }
    protected int? ScopeGroup { get; set; }
    protected int? ScopeProduct { get; set; }
    protected int? ScopeSub { get; set; }
    protected bool IsLoading { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await TokenService.InitializeTokenAsync();
        await LoadList();
    }

    protected async Task LoadList()
    {
        IsLoading = true;
        Audits = await Repo.GetListAsync(SelectedStoreId, StatusFilter);
        IsLoading = false;
    }

    protected async Task StartNew()
    {
        var id = await Repo.StartAsync(SelectedStoreId ?? 0, ScopeGroup, ScopeProduct, ScopeSub);
        if (id > 0) { await OpenAudit(id, true); }
    }

    protected async Task OpenAudit(int id, bool blind)
    {
        IsBlind = blind;
        Detail = await Repo.GetAsync(id, blind);
        Screen = Detail?.Header.Status switch
        {
            "counting" => "count",
            "with_manager" => "mgr",
            "with_director" => "dir",
            _ => "vch"
        };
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
