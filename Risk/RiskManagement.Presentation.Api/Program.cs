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
});
services.AddAuthorization(o => o.AddPolicy("Risk", p => p.RequireAuthenticatedUser()
    .RequireAssertion(c => c.User.FindAll("scope").Any(x => x.Value.Split(' ').Contains(scope)))));
services.AddControllers();
services.AddHttpContextAccessor();
services.AddHttpClient("UserManagement", c => { c.BaseAddress = url; c.Timeout = TimeSpan.FromSeconds(8); })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
services.AddScoped<UserManagementAclService>(sp => {
    var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("UserManagement");
    client.DefaultRequestHeaders.Authorization = System.Net.Http.Headers.AuthenticationHeaderValue.Parse(
        sp.GetRequiredService<IHttpContextAccessor>().HttpContext!.Request.Headers.Authorization.ToString());
    return new UserManagementAclService(client, clientId);
});
services.AddScoped<IUserManagement>(sp => sp.GetRequiredService<UserManagementAclService>());
services.AddScoped<IOrganizationDirectory>(sp => sp.GetRequiredService<UserManagementAclService>());
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
{
    container.RegisterModule<EpcModule>();
    container.RegisterModule(new RiskManagementModule(connection));
});
var app = builder.Build();
ServiceLocator.SetCurrent(new RequestScopedServiceLocator(
    app.Services.GetAutofacRoot(), app.Services.GetRequiredService<IHttpContextAccessor>()));
app.UseDefaultFiles();
app.UseStaticFiles();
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
