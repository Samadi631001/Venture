namespace RiskManagement;
public class RiskTypeCommandFacade(RiskTypeHandler handler) : IRiskTypeCommandFacade
{
    public Task<int?> Save(Guid p, RiskType item, CancellationToken ct) => handler.Handle(new SaveRiskType(p,item),ct);
    public Task<bool> Delete(Guid p,int id,long revision,CancellationToken ct) => handler.Handle(new DeleteRiskType(p,id,revision),ct);
}
