using Microsoft.EntityFrameworkCore;
using RiskManagement;
var user=Guid.NewGuid();
var actor=Guid.NewGuid();
var pos=Guid.NewGuid();
var other=Guid.NewGuid();
var directory=new DirectoryStub();
var resolver=new ActingIdentityResolver(directory);
var direct=new IdentityRow(user,pos,"","",false,1);
var delegated=new IdentityRow(actor,other,"","",true,2);
directory.Rows=[direct,delegated];
int checks=0;
void Check(bool pass){if(!pass) throw new Exception($"Failed {checks+1}");checks++;}
Task<Guid?> Resolve(Guid a,Guid p,string permission=Permissions.Read) =>
    resolver.Resolve(user,pos,a,p,permission,default);
Check(await Resolve(user,pos)==pos);
Check(await Resolve(actor,other)==other);
Check(await Resolve(user,other)==null);
Check(await Resolve(actor,pos)==null);
Check(await Resolve(user,Guid.Empty)==null);
Check(await Resolve(user,pos,Permissions.Write)==null);
Check(await Resolve(actor,other,Permissions.Delete)==null);
directory.Rows=[direct,direct];
Check(await Resolve(user,pos)==null);
directory.Rows=[delegated with {IsDelegate=false}];
Check(await Resolve(actor,other)==null);
directory.Rows=[];
Check(await Resolve(user,pos)==null);
var handler=new RiskTypeHandler(new Store());
foreach(var item in new RiskType[]{new(0," ",0,pos),new(1,"x",0,pos),new(0,"x",1,pos),new(0,"x",0,Guid.Empty),new(0,new string('x',301),0,pos)}){
    try{await handler.Handle(new SaveRiskType(pos,item),default);Check(false);}
    catch(ArgumentException){Check(true);}
}
Check(await handler.Handle(new SaveRiskType(pos,new(0," x ",0,pos)),default)==1);

var scaleStore = new ScaleStore();
var probability = new ProbabilityHandler(scaleStore);
var consequence = new ConsequenceHandler(scaleStore);
var a = new Probability(0," کم ",0,"A",null,null);
var b = new Consequence(0," محدود ",0,0,null,null);
Check(await probability.Handle(new SaveProbability(pos,a),default)==2);
Check(await consequence.Handle(new SaveConsequence(pos,b),default)==3);
async Task Reject(Func<Task> act){
    try { await act(); Check(false); }
    catch(ArgumentException) { Check(true); }
}
foreach(var item in new[]{a with {Abbreviation=" "}, a with {Abbreviation="AB"}, a with {Title=""},a with {Comment=new string('x',201)}})
    await Reject(()=>probability.Handle(new SaveProbability(pos,item),default));
foreach(var item in new[]{b with {Number=null},b with {Title=" "},b with {LatinDesc=new string('x',51)},b with {Id=2}})
    await Reject(()=>consequence.Handle(new SaveConsequence(pos,item),default));
await Reject(()=>probability.Handle(new DeleteProbability(Guid.Empty,1,1),default));
await Reject(()=>consequence.Handle(new DeleteConsequence(pos,1,0),default));
await using var sqlite = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
await sqlite.OpenAsync();
var writeOptions = new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlite(sqlite).Options;
var readOptions = new DbContextOptionsBuilder<RiskManagementQueryContext>().UseSqlite(sqlite).Options;
await using var db = new RiskManagementCommandContext(writeOptions);
await using var read = new RiskManagementQueryContext(readOptions);
await db.Database.EnsureCreatedAsync();
var types = new RiskTypeRepository(db);
var probs = new ProbabilityRepository(db);
var cons = new ConsequenceRepository(db);
var type = new RiskType(0,"نوع",0,Guid.NewGuid());
var typeId = (await types.Save(pos,type,default))!.Value;
Check(typeId>0);
Check(await probs.Save(pos,a,default)>0);
Check(await cons.Save(pos,b,default)>0);
var typesQuery = new RiskTypeQuery(read);
var probsQuery = new ProbabilityQuery(read);
var consQuery = new ConsequenceQuery(read);
Check((await typesQuery.Handle(new(pos),default)).Single().Title==type.Title);
Check((await probsQuery.Handle(new(pos),default)).Single().Abbreviation=="A");
Check((await consQuery.Handle(new(pos),default)).Single().Number==0);
Check((await typesQuery.Handle(new(other),default)).Count==0);
Check((await probsQuery.Handle(new(other),default)).Count==0);
Check((await consQuery.Handle(new(other),default)).Count==0);
Check(!read.ChangeTracker.Entries().Any());
var changed = type with {Id=typeId,Revision=1,Title="جدید"};
Check(await types.Save(other,changed,default)==null);
Check(!await types.Remove(other,typeId,1,default));
Check(await types.Save(pos,changed,default)==typeId);
Check(await types.Save(pos,changed,default)==null);
Check(!await types.Remove(pos,typeId,1,default));
Check((await typesQuery.Handle(new(pos),default)).Single().Revision==2);
Check(await types.Remove(pos,typeId,2,default));
Check((await typesQuery.Handle(new(pos),default)).Count==0);
var used = new RiskTypeEntity{PositionGuid=pos,Title="سابقه",UnitGuid=Guid.NewGuid(),LegacyId=9,HasLegacyReferences=true};
db.Add(used);
await db.SaveChangesAsync();
Check(!await types.Remove(pos,used.Id,1,default));
Check(await types.Save(other,type with {Title=used.Title},default)>0);
await using var duplicate = new RiskManagementCommandContext(writeOptions);
duplicate.Add(new RiskTypeEntity{PositionGuid=pos,Title=used.Title,UnitGuid=Guid.NewGuid()});
try{await duplicate.SaveChangesAsync();Check(false);}
catch(DbUpdateException ex) when(ex.InnerException is Microsoft.Data.Sqlite.SqliteException {SqliteExtendedErrorCode:2067}){Check(true);}
try{await read.SaveChangesAsync();Check(false);}catch(NotSupportedException){Check(true);}
await using var legacy = new LegacyImport.Source(new DbContextOptionsBuilder<LegacyImport.Source>()
    .UseSqlServer("Server=localhost;Database=Offline;Integrated Security=true").Options);
foreach (var table in new[]{"RiskType","Probability","Consequence","RiskMain","RiskDtl","GradeRisk","RiskAnalize","RiskAnalizeLog"})
    Check(legacy.Rows(table).ToQueryString().Contains(table));
var referenceColumn = "Consequence_AfterFkey";
Check(legacy.Rows("RiskAnalizeLog").Select(x=>EF.Property<int?>(x,referenceColumn))
    .Distinct().ToQueryString().Contains(referenceColumn));
Console.WriteLine($"{checks} checks passed");
class DirectoryStub:IUserManagement{
 public Task<UnitView[]> Units(CancellationToken ct)=>Task.FromResult(Array.Empty<UnitView>());
 public IdentityRow[] Rows=[];
 public Task<IdentityRow[]> Positions(Guid user,Guid active,CancellationToken ct)=>Task.FromResult(Rows);
 public Task<bool> Allows(IdentityRow row,string permission,CancellationToken ct)=>Task.FromResult(permission==Permissions.Read);
}
class Store:IRiskTypeRepository{
 public Task<int?> Save(Guid position,RiskType item,CancellationToken ct)=>Task.FromResult<int?>(item.Title=="x"?1:null);
 public Task<bool> Remove(Guid position,int id,long revision,CancellationToken ct)=>throw new NotImplementedException();
}

class ScaleStore:IProbabilityRepository,IConsequenceRepository
{
    public Task<int?> Save(Guid p,Probability item,CancellationToken ct)=>Task.FromResult<int?>(item.Title=="کم"?2:null);
    public Task<int?> Save(Guid p,Consequence item,CancellationToken ct)=>Task.FromResult<int?>(item.Title=="محدود"?3:null);
    public Task<bool> Remove(Guid p,int id,long revision,CancellationToken ct)=>throw new NotImplementedException();
}
