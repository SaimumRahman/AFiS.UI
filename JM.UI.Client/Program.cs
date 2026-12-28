using JM.Infrastructure.ExceptionHandler;
using JM.UI.Client.Services;
using JM.UI.DataService;
using JM.UI.Entities.Model;
using JM.UI.Entities.Services;
using JM.UI.Service;
using JM.UI.Service.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Radzen;
using RadzenBlazorDemos.Server.Data;

var builder = WebApplication.CreateBuilder(args);

// Bind configurations
var appSettingsSection = builder.Configuration.GetSection("AppSettings");
var appSettings = appSettingsSection.Get<AppSetting>();
builder.Services.AddSingleton(appSettings);
builder.Services.Configure<AppSetting>(appSettingsSection);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents().AddHubOptions(o =>
    {
        o.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    });

// 🔐 Configure Authorization for Blazor Server
builder.Services.AddAuthorizationCore();

// 🔐 Use custom authorization handler that doesn't trigger authentication challenges
// This allows Blazor's AuthorizeRouteView to handle unauthorized access
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();

// 🔐 Register Custom Authentication State Provider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Add Radzen.Blazor services
builder.Services.AddRadzenComponents();
builder.Services.AddRadzenQueryStringThemeService();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ExampleService>();
builder.Services.AddScoped<PurchaseReportService>();
builder.Services.AddScoped<BookingReportService>();
builder.Services.AddScoped<CustomerWiseSalesDetailReportService>();
builder.Services.AddScoped<CustomerSalesReportPdfService>();
builder.Services.AddScoped<LedgerReportPdfService>();
builder.Services.AddScoped<ItemStatementPdfService>();
builder.Services.AddScoped<ExchangeReportService>();
builder.Services.AddScoped<GroupWiseSalesSummaryReportService>();
builder.Services.AddScoped<GroupWiseSalesDetailsReportService>();
builder.Services.AddScoped<InvoiceWiseSaleSummaryReportService>();
builder.Services.AddScoped<PayTypeWiseSalesDetailsReportService>();
builder.Services.AddScoped<PurchaseDetailReportService>();
builder.Services.AddScoped<SalesmanWiseDetailedReportService>();
builder.Services.AddScoped<SalesComparisonReportService>();
builder.Services.AddScoped<SalesSvReportPdfService>();
builder.Services.AddScoped<SalesBookingReportPdfService>();
builder.Services.AddScoped<CounterClosingReportPdfService>();
builder.Services.AddScoped<CollectionSummaryReportPdfService>();
builder.Services.AddScoped<StockAgingReportPdfService>();
builder.Services.AddScoped<SaleAnalysisReportPdfService>();
builder.Services.AddScoped<SalesmanWiseSummaryReportService>();
builder.Services.AddScoped<StockTransferChallanService>();
builder.Services.AddScoped<BarcodePrintPdfService>();
builder.Services.AddScoped<PosInvoicePdfService>();
builder.Services.AddDbContextFactory<NorthwindContext>();
builder.Services.AddScoped<INavigationGuardService, NavigationGuardService>();
builder.Services.AddAIChatService(options =>
    builder.Configuration.GetSection("AIChatService").Bind(options));

builder.Services.AddLocalization();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue;
});

builder.Services.AddScoped<CircuitHandlerService>();
builder.Services.AddScoped<CircuitHandler>(sp => sp.GetRequiredService<CircuitHandlerService>());
builder.Services.AddScoped<ITokenProvider, CircuitTokenProvider>();
builder.Services.AddHttpClient<ITokenService, TokenService>((serviceProvider, client) =>
{
    var apiSettings = serviceProvider.GetRequiredService<IOptions<AppSetting>>().Value;
    client.BaseAddress = new Uri(apiSettings.BaseUrlAuth);
    client.Timeout = TimeSpan.FromSeconds(apiSettings.Timeout);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddScoped<IPermissionService, PermissionService>();
// T2.5: key path from configuration (no hard-coded path).
var dpKeyPath = builder.Configuration["DataProtection:KeyPath"] ?? @"C:\Staging\AFiS\keys";
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dpKeyPath))
    .SetApplicationName(builder.Configuration["DataProtection:ApplicationName"] ?? "JM-AFiS-ERP");

builder.Services.AddHttpClient("MainApi", (serviceProvider, client) =>
{
    var apiSettings = serviceProvider.GetRequiredService<IOptions<AppSetting>>().Value;
    client.BaseAddress = new Uri(apiSettings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(apiSettings.Timeout);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
    // Attach the bearer token asynchronously (via TokenService.GetTokenAsync, which
    // falls back to ProtectedLocalStorage without blocking the circuit dispatcher).
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddScoped<AuthTokenHandler>();
builder.Services.AddHttpClient("AuthApi", (serviceProvider, client) =>
    {
        var apiSettings = serviceProvider.GetRequiredService<IOptions<AppSetting>>().Value;
        client.BaseAddress = new Uri(apiSettings.BaseUrlAuth);
        client.Timeout = TimeSpan.FromSeconds(apiSettings.Timeout);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    })
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddSingleton<ILogger, Logger<ErrorDetails>>();
builder.Services.AddDataService();
builder.Services.AddService();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins(
              "http://144.79.133.21:1003",
              "http://localhost:1003",
              "http://localhost:5000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowBlazor");
app.UseAntiforgery();

// 🔐 Authorization middleware (with custom handler to prevent challenges)
app.UseAuthorization();

app.MapRazorPages();
app.MapRazorComponents<JM.UI.Client.App>().AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();
public class BlazorAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        // Don't challenge or forbid - just continue to next middleware
        // Blazor's AuthorizeRouteView will handle showing NotAuthorized content
        return next(context);
    }
}
