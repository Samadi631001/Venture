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
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);
string Setting(string key) => !string.IsNullOrWhiteSpace(builder.Configuration[key])
    ? builder.Configuration[key]! : throw new InvalidOperationException(key);
var connection = Setting("ConnectionStrings:Risk");
if (args is ["import-legacy", var mappingFile])
{
    await LegacyImport.Run(Setting("ConnectionStrings:Legacy"), connection, mappingFile);
    return;
}
var clientId = Setting("Auth:ClientId");
var authority = Setting("Auth:Authority");
var scope = Setting("Auth:Scope");
var url = new Uri(Setting("UserManagementUrl").TrimEnd('/') + "/");
if (url.Scheme != "https") throw new InvalidOperationException("HTTPS required");
var services = builder.Services;
services.AddAuthentication("Bearer").AddJwtBearer(o => {
    o.Authority = authority;
    o.Audience = Setting("Auth:Audience");
    o.MapInboundClaims = false;
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Path.StartsWithSegments(NotificationsHub.Path) &&
                context.Request.Query.TryGetValue("access_token", out var token))
                context.Token = token.ToString();
            return Task.CompletedTask;
        }
    };
});
services.AddAuthorization(o => o.AddPolicy("Risk", p => p.RequireAuthenticatedUser()
    .RequireAssertion(c => c.User.FindAll("scope").Any(x => x.Value.Split(' ').Contains(scope)))));
services.AddRazorPages();
services.AddSwaggerGen();
services.AddMemoryCache();
services.AddResponseCompression();
var origins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
services.AddCors(options => options.AddPolicy("Risk", policy =>
{
    if (origins.Length > 0) policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
}));
services.AddScoped<IActingIdentityResolver, RiskManagement.Presentation.Api.ActingIdentityResolver>();
services.AddSignalR();
services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();
services.AddSingleton<SsoRealtimeRelay>();
services.AddSingleton<IRealtimeBroadcaster, RealtimeBroadcaster>();
services.AddHostedService<SsoRealtimeRelayWorker>();
services.AddHttpClient(SsoRealtimeRelayWorker.HttpClientName, c => c.Timeout = TimeSpan.FromSeconds(10));
services.AddControllers(options =>
{
    options.Filters.Add<CallerIdentityFilter>();
    options.Filters.Add<RealtimeFlushFilter>();
});
services.AddHttpContextAccessor();
services.AddHttpClient("UserManagement", c => { c.BaseAddress = url; c.Timeout = TimeSpan.FromSeconds(8); })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
services.AddScoped<UserManagementAclService>(sp => {
    var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("UserManagement");
    var request = sp.GetRequiredService<IHttpContextAccessor>().HttpContext!.Request;
    client.DefaultRequestHeaders.Authorization = request.Path.StartsWithSegments(NotificationsHub.Path) &&
        request.Query.TryGetValue("access_token", out var token)
        ? new("Bearer", token.ToString())
        : System.Net.Http.Headers.AuthenticationHeaderValue.TryParse(request.Headers.Authorization.ToString(), out var header) ? header : null;
    return new UserManagementAclService(client, clientId);
});
services.AddScoped<IUserManagement>(sp => sp.GetRequiredService<UserManagementAclService>());
services.AddScoped<IOrganizationDirectory>(sp => sp.GetRequiredService<UserManagementAclService>());
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterModule<EpcModule>();
    container.RegisterModule(new RiskManagementModule(connection,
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
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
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
