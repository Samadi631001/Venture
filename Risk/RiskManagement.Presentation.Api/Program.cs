using RiskManagement.Presentation.Api;
using RiskManagement.Presentation.Api.Realtime;
using RiskManagement.Presentation.Api.Filters;
using RiskManagement.Domain.Shared.Access;
using RiskManagement.Domain.Shared.Notifications;
using RiskManagement.Infrastructure.Configuration.Notifications;
using RiskManagement.Infrastructure.Acl;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Epc.Autofac;
using Epc.Core;
using RiskManagement.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using RiskManagement;
using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);
string Setting(string key) => !string.IsNullOrWhiteSpace(builder.Configuration[key])
    ? builder.Configuration[key]! : throw new InvalidOperationException(key);
var connectionString = builder.Configuration.GetConnectionString("Application");
if (string.IsNullOrWhiteSpace(connectionString))
    connectionString = Setting("ConnectionStrings:Risk");
if (args is ["import-legacy", var mappingFile])
{
    await LegacyImport.Run(Setting("ConnectionStrings:Legacy"), connectionString, mappingFile);
    return;
}
var clientId = Setting("Auth:ClientId");
var url = new Uri(Setting("UserManagementUrl").TrimEnd('/') + "/");
if (url.Scheme != "https") throw new InvalidOperationException("HTTPS required");
builder.Services.AddRazorPages();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
});
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("Risk", policy =>
{
    if (allowedOrigins.Length > 0) policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
}));
builder.Services.AddScoped<IActingIdentityResolver, RiskManagement.Presentation.Api.ActingIdentityResolver>();
builder.Services.AddSignalR();
builder.Services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();
builder.Services.AddSingleton<SsoRealtimeRelay>();
builder.Services.AddSingleton<IRealtimeBroadcaster, RealtimeBroadcaster>();
builder.Services.AddHostedService<SsoRealtimeRelayWorker>();
builder.Services.AddHttpClient(SsoRealtimeRelayWorker.HttpClientName, c => c.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddControllers(options =>
{
    options.Filters.Add<CallerIdentityFilter>();
    options.Filters.Add<RealtimeFlushFilter>();
}).AddNewtonsoftJson();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient("UserManagement", c => { c.BaseAddress = url; c.Timeout = TimeSpan.FromSeconds(8); })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
builder.Services.AddScoped<UserManagementAclService>(sp => {
    var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("UserManagement");
    var request = sp.GetRequiredService<IHttpContextAccessor>().HttpContext!.Request;
    client.DefaultRequestHeaders.Authorization = request.Path.StartsWithSegments(NotificationsHub.Path) &&
        request.Query.TryGetValue("access_token", out var token)
        ? new("Bearer", token.ToString())
        : System.Net.Http.Headers.AuthenticationHeaderValue.TryParse(request.Headers.Authorization.ToString(), out var header) ? header : null;
    return new UserManagementAclService(client, clientId);
});
builder.Services.AddScoped<IUserManagement>(sp => sp.GetRequiredService<UserManagementAclService>());
builder.Services.AddScoped<IOrganizationDirectory>(sp => sp.GetRequiredService<UserManagementAclService>());
builder.Services.AddRiskAuthentication(builder.Configuration);
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterModule<EpcModule>();
    container.RegisterModule(new RiskManagementModule(connectionString,
        builder.Configuration.GetSection("WorkflowRoutes").Get<RiskManagement.Domain.WorkflowAgg.WorkflowRoute[]>()));
});
var app = builder.Build();
ServiceLocator.SetCurrent(new RequestScopedServiceLocator(
    app.Services.GetAutofacRoot(), app.Services.GetRequiredService<IHttpContextAccessor>()));
app.ConfigureExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("fa-IR")
    .AddSupportedCultures("fa-IR", "en-US").AddSupportedUICultures("fa-IR", "en-US"));
app.UseResponseCompression();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Risk");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiXssMiddleware();
app.MapRazorPages();
app.MapHub<NotificationsHub>(NotificationsHub.Path);
app.Use(async (http,next) =>
{
    try { await next(); }
    catch (DbUpdateException ex) when (!http.Response.HasStarted &&
        (ex is DbUpdateConcurrencyException || ex.InnerException is Microsoft.Data.SqlClient.SqlException {Number:2601 or 2627 or 547}))
    {
        http.Response.StatusCode = 409;
        await http.Response.WriteAsJsonAsync(Epc.Company.Query.Result<bool>.Failure(false,"رکورد تغییر کرده، تکراری است یا سابقه دارد."));
    }
});
app.MapControllers().RequireAuthorization("Risk");
app.MapFallbackToFile("index.html");
app.Run();
