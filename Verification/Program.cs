using RiskManagement.Infrastructure.Persistence;
using RiskManagement.Presentation.Api;
using RiskManagement.Domain.Shared.Notifications;
using RiskManagement.Infrastructure.Configuration.Notifications;
using RiskManagement.Presentation.Api.Realtime;
using RiskManagement.Presentation.Api.Filters;
using RiskManagement.Domain.Shared.Access;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Autofac.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.Http.Json;
using Autofac;
using Epc.Autofac;
using Epc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RiskManagement;
using RiskManagement.Infrastructure.Configuration;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using RiskManagement.Application.Contracts.RiskType;
using RiskManagement.Application.Contracts.Probability;
using RiskManagement.Application.Contracts.Consequence;

var actor=Guid.NewGuid();
var own=Guid.NewGuid();
var other=Guid.NewGuid();
var unit=Guid.NewGuid();
var directory=new DirectoryStub(actor,own,other,unit);
var http=new HttpContextAccessor();
var b=new ContainerBuilder();
b.RegisterModule<EpcModule>();
b.RegisterModule(new RiskManagementModule("unused"));
b.RegisterInstance(http).As<IHttpContextAccessor>();
b.RegisterInstance(directory).As<IUserManagement>();
b.RegisterInstance(new ConfigurationBuilder().Build()).As<IConfiguration>();
await using var connection=new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
b.Register(_=>new RiskManagementCommandContext(new DbContextOptionsBuilder<RiskManagementCommandContext>()
    .UseSqlite(connection).Options)).AsSelf().As<DbContext>().InstancePerLifetimeScope();
b.Register(_=>new RiskManagementQueryContext(new DbContextOptionsBuilder<RiskManagementQueryContext>()
    .UseSqlite(connection).Options)).AsSelf().InstancePerLifetimeScope();
await using var root=b.Build();
ServiceLocator.SetCurrent(new RequestScopedServiceLocator(root,http));
await using(var init=root.BeginLifetimeScope()) await init.Resolve<DbContext>().Database.EnsureCreatedAsync();
int count=0;
void Check(bool ok){if(!ok)throw new Exception($"Failure {count+1}");count++;}
async Task Request(Guid position,Func<ILifetimeScope,Task> action)
{
    await using var scope=root.BeginLifetimeScope();
    var h=new DefaultHttpContext {RequestServices=new Provider(scope)};
    h.User=new(new System.Security.Claims.ClaimsIdentity([new("id",actor.ToString()),new("activatedPosition",own.ToString())],"test"));
    h.Request.Headers["X-Position-Guid"]=position.ToString();
    h.Request.Headers["X-Acting-User"]=actor.ToString();
    http.HttpContext=h;
    try {await action(scope);} finally {http.HttpContext=null;}
}
Guid id=default;
await Request(own,async scope=>{
    var cmd=scope.Resolve<IRiskTypeCommandFacade>();
    Check(!(await cmd.Create(new() { Title = "عنوان", UnitGuid = Guid.Empty })).IsSuccess);
    id=(await cmd.Create(new() { Title = "عنوان", UnitGuid = unit })).Data;
    Check(id!=Guid.Empty);
    Check(!(await cmd.Create(new() { Title = "عنوان", UnitGuid = unit })).IsSuccess);
    Check((await scope.Resolve<IProbabilityCommandFacade>().Create(new() { Title = "کم", Abbreviation = "A" })).IsSuccess);
    Check(!(await scope.Resolve<IProbabilityCommandFacade>().Create(new() { Title = "زیاد", Abbreviation = "A" })).IsSuccess);
    Check((await scope.Resolve<IConsequenceCommandFacade>().Create(new() { Title = "متوسط", Number = 2 })).IsSuccess);
});
await Request(other,async scope=>{
    Check((await scope.Resolve<IRiskTypeQueryFacade>().List()).Data.Count==0);
    Check(!(await scope.Resolve<IRiskTypeQueryFacade>().GetDetails(id)).IsSuccess);
    Check(!(await scope.Resolve<IRiskTypeCommandFacade>().Delete(id,1)).IsSuccess);
    Check((await scope.Resolve<IProbabilityQueryFacade>().List()).Data.Count==0);
    Check((await scope.Resolve<IConsequenceQueryFacade>().List()).Data.Count==0);
});
await Request(Guid.NewGuid(),async scope=>Check(!(await scope.Resolve<IRiskTypeQueryFacade>().List()).IsSuccess));
await Request(own,async scope=>{
    var cmd=scope.Resolve<IRiskTypeCommandFacade>();
    var query=scope.Resolve<IRiskTypeQueryFacade>();
    Check((await query.GetDetails(id)).Data.UnitGuid==unit);
    Check((await cmd.Edit(new() { Guid = id, Revision = 1, Title = "ویرایش", UnitGuid = unit })).IsSuccess);
    Check(!(await cmd.Edit(new() { Guid = id, Revision = 1, Title = "قدیمی", UnitGuid = unit })).IsSuccess);
    Check((await query.GetForCombo()).Data.Single().Title=="ویرایش");
    Check(!(await cmd.Delete(id,1)).IsSuccess);
    Check((await cmd.Delete(id,2)).IsSuccess);
    Check((await query.List()).Data.Count==0);
});
var delegated=Guid.NewGuid();
var delegatePosition=Guid.NewGuid();
var resolver=new RiskManagement.ActingIdentityResolver(new DelegatedDirectory(delegated, delegatePosition));
Check(await resolver.Resolve(actor,own,delegated,delegatePosition,"RiskType.Read",default)==delegatePosition);
Check(await resolver.Resolve(actor,own,delegated,delegatePosition,"RiskType.Delete",default)==null);
Check(await resolver.Resolve(actor,own,actor,delegatePosition,"RiskType.Read",default)==null);
Check(await resolver.Resolve(actor,own,delegated,own,"RiskType.Read",default)==null);
Check(await resolver.Resolve(actor,Guid.Empty,delegated,delegatePosition,"RiskType.Read",default)==null);
Check(await resolver.Resolve(actor,own,delegated,Guid.Empty,"RiskType.Read",default)==null);
await Request(own,async scope=>{
    var cmd=scope.Resolve<IProbabilityCommandFacade>();
    Check(!(await cmd.Create(new() { Title = "مورد", Abbreviation = "AB" })).IsSuccess);
    Check(!(await cmd.Create(new() { Title = "مورد", Abbreviation = " " })).IsSuccess);
    Check(!(await cmd.Create(new() { Title = " ", Abbreviation = "Q" })).IsSuccess);
    Check(!(await cmd.Create(new() { Title = "مورد", Abbreviation = "Q", LatinDesc = new string('a',51) })).IsSuccess);
    var prob=(await scope.Resolve<IProbabilityQueryFacade>().List()).Data.Single();
    Check((await cmd.Edit(new() { Guid = prob.Guid, Revision = 1, Title = "متوسط", Abbreviation = "B" })).IsSuccess);
    Check(!(await cmd.Delete(prob.Guid,1)).IsSuccess);
    Check((await cmd.Delete(prob.Guid,2)).IsSuccess);
    var consequence=(await scope.Resolve<IConsequenceQueryFacade>().List()).Data.Single();
    var severity=scope.Resolve<IConsequenceCommandFacade>();
    Check(!(await severity.Create(new() { Title = "متوسط", Number = 3 })).IsSuccess);
    Check(!(await severity.Create(new() { Title = "کم", Number = 3, Comment = new string('x',201) })).IsSuccess);
    Check((await severity.Edit(new() { Guid = consequence.Guid, Revision = 1, Title = "جدید", Number = 3 })).IsSuccess);
    Check((await severity.Delete(consequence.Guid,2)).IsSuccess);
});
await using(var seed=root.BeginLifetimeScope()){
    var db=seed.Resolve<RiskManagementCommandContext>();
    var legacyRow=new RiskManagement.Domain.RiskTypeAgg.RiskType(actor,own,"دارای سابقه",unit);
    legacyRow.MarkImported(5,true);
    db.Add(legacyRow);
    await db.SaveChangesAsync();
    await Request(own,async scope=>Check(!(await scope.Resolve<IRiskTypeCommandFacade>().Delete(legacyRow.Guid,1)).IsSuccess));
}
var host = WebApplication.CreateBuilder();
host.WebHost.UseTestServer();
var authentication = new AuthenticationChecks(actor, own);
authentication.Register(host);
host.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
host.Services.AddScoped<IActingIdentityResolver, RiskManagement.Presentation.Api.ActingIdentityResolver>();
host.Services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();
host.Services.AddSingleton<IRealtimeBroadcaster, TestBroadcast>();
host.Services.AddSingleton<IOrganizationDirectory>(new TestOrganization(other,own,unit));
host.Services.AddControllers(o => { o.Filters.Add<CallerIdentityFilter>(); o.Filters.Add<RealtimeFlushFilter>(); }).AddNewtonsoftJson().AddApplicationPart(typeof(RiskManagement.Presentation.Api.Controllers.RiskTypeController).Assembly);
host.Services.AddHttpContextAccessor();
host.Host.ConfigureContainer<ContainerBuilder>(c=>{
    c.RegisterModule<EpcModule>();
    c.RegisterModule(new RiskManagementModule("unused"));
    c.RegisterInstance(directory).As<IUserManagement>();
    c.Register(scope=>new RiskManagementCommandContext(new DbContextOptionsBuilder<RiskManagementCommandContext>()
        .UseSqlite(connection).Options, scope.Resolve<IPositionContext>())).AsSelf().As<DbContext>().InstancePerLifetimeScope();
    c.Register(scope=>new RiskManagementQueryContext(new DbContextOptionsBuilder<RiskManagementQueryContext>()
        .UseSqlite(connection).Options, scope.Resolve<IPositionContext>())).AsSelf().InstancePerLifetimeScope();
});
await using var server=host.Build();
ServiceLocator.SetCurrent(new RequestScopedServiceLocator(server.Services.GetAutofacRoot(),server.Services.GetRequiredService<IHttpContextAccessor>()));
server.UseRouting();
server.UseAuthentication();
server.UseAuthorization();
server.ConfigureExceptionHandler();
server.UseAntiXssMiddleware();
server.MapControllers().RequireAuthorization("Risk");
await server.StartAsync();
var client=server.GetTestClient();
await authentication.VerifyAsync(client);
client.DefaultRequestHeaders.Add("X-Position-Guid",own.ToString());
client.DefaultRequestHeaders.Add("X-Acting-User",actor.ToString());
var created=await client.PostAsJsonAsync("/api/RiskType/Create",new{title="HTTP",unitGuid=unit});
Check(created.IsSuccessStatusCode);
var key=(await created.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("data").GetGuid();
Check(key!=Guid.Empty);
Check((await client.GetAsync("/api/RiskType/GetForEdit/"+key)).IsSuccessStatusCode);
Check((await client.PostAsJsonAsync("/api/RiskType/Edit",new{guid=key,revision=1,title="Changed",unitGuid=unit})).IsSuccessStatusCode);
Check((await client.PostAsJsonAsync("/api/RiskType/Delete/"+key+"?revision=2",new{})).IsSuccessStatusCode);
Check((await client.PostAsJsonAsync("/api/Probability/Create",new{title="X",abbreviation="AB"})).StatusCode==System.Net.HttpStatusCode.BadRequest);
Check((await client.PostAsJsonAsync("/api/Consequence/Create",new{title="X"})).StatusCode==System.Net.HttpStatusCode.BadRequest);
Check((await client.PostAsJsonAsync("/api/Consequence/Create",new{title="X",number=0})).IsSuccessStatusCode);
await using var legacy = new LegacyImport.Source(new DbContextOptionsBuilder<LegacyImport.Source>()
    .UseSqlServer("Server=localhost;Database=Offline;Integrated Security=true").Options);
foreach (var table in new[]{"RiskType","Probability","Consequence","RiskMain","RiskDtl","GradeRisk","RiskAnalize","RiskAnalizeLog"})
    Check(legacy.Rows(table).ToQueryString().Contains(table));
var referenceColumn = "Consequence_AfterFkey";
Check(legacy.Rows("RiskAnalizeLog").Select(x=>EF.Property<int?>(x,referenceColumn))
    .Distinct().ToQueryString().Contains(referenceColumn));
await RouteChecks.Run(client, unit, own, other);
await SchemaChecks.Run();
await DirectoryChecks.Run();
Console.WriteLine($"{count} EPC integration checks passed");
class Provider(ILifetimeScope scope):IServiceProvider
{
    public object? GetService(Type t)=>scope.ResolveOptional(t);
}
class DirectoryStub(Guid user,Guid first,Guid second,Guid unit):IUserManagement
{
    public Task<UnitView[]> Units(CancellationToken ct)=>Task.FromResult<UnitView[]>([new(unit,"اداره")]);
    public Task<IdentityRow[]> Positions(Guid u,Guid active,CancellationToken ct)=>Task.FromResult<IdentityRow[]>(
        [new(user,first,"اول","کاربر",false,1),new(user,second,"دوم","کاربر",false,2)]);
    public Task<bool> Allows(IdentityRow row,string permission,CancellationToken ct)=>Task.FromResult(true);
}
class DelegatedDirectory(Guid actor, Guid position) : IUserManagement
{
    public Task<UnitView[]> Units(CancellationToken ct)=>Task.FromResult(Array.Empty<UnitView>());
    public Task<IdentityRow[]> Positions(Guid u,Guid active,CancellationToken ct)=>
        Task.FromResult<IdentityRow[]>([new(actor,position,"مدیر","نماینده",true,7)]);
    public Task<bool> Allows(IdentityRow row,string permission,CancellationToken ct)=>
        Task.FromResult(row.IsDelegate && row.Id==7 && permission=="RiskType.Read");
}
