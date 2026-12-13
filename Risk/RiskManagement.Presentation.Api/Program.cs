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
services.AddScoped<IUserManagement>(sp => {
    var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("UserManagement");
    client.DefaultRequestHeaders.Authorization = System.Net.Http.Headers.AuthenticationHeaderValue.Parse(
        sp.GetRequiredService<IHttpContextAccessor>().HttpContext!.Request.Headers.Authorization.ToString());
    return new UserManagementAclService(client, clientId);
});
services.AddScoped<ActingIdentityResolver>();
services.AddDbContext<RiskManagementCommandContext>(o => o.UseSqlServer(connection));
services.AddDbContext<RiskManagementQueryContext>(o => o.UseSqlServer(connection));
services.AddScoped<IRiskTypeRepository, RiskTypeRepository>();
services.AddScoped<RiskTypeQuery>();
services.AddScoped<RiskTypeHandler>();
services.AddScoped<IRiskTypeCommandFacade,RiskTypeCommandFacade>();
services.AddScoped<IRiskTypeQueryFacade,RiskTypeQueryFacade>();
services.AddScoped<IProbabilityRepository, ProbabilityRepository>();
services.AddScoped<ProbabilityQuery>();
services.AddScoped<ProbabilityHandler>();
services.AddScoped<IProbabilityCommandFacade,ProbabilityCommandFacade>();
services.AddScoped<IProbabilityQueryFacade,ProbabilityQueryFacade>();
services.AddScoped<IConsequenceRepository, ConsequenceRepository>();
services.AddScoped<ConsequenceQuery>();
services.AddScoped<ConsequenceHandler>();
services.AddScoped<IConsequenceCommandFacade,ConsequenceCommandFacade>();
services.AddScoped<IConsequenceQueryFacade,ConsequenceQueryFacade>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers().RequireAuthorization("Risk");
app.Run();
