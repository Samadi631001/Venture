namespace RiskManagement;
public class ConsequenceCommandFacade(ConsequenceHandler handler) : IConsequenceCommandFacade
{
    public Task<int?> Save(Guid p, Consequence item, CancellationToken ct) => handler.Handle(new SaveConsequence(p,item),ct);
    public Task<bool> Delete(Guid p,int id,long revision,CancellationToken ct) => handler.Handle(new DeleteConsequence(p,id,revision),ct);
}
