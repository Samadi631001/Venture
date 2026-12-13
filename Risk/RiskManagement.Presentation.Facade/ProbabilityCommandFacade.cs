namespace RiskManagement;
public class ProbabilityCommandFacade(ProbabilityHandler handler) : IProbabilityCommandFacade
{
    public Task<int?> Save(Guid p, Probability item, CancellationToken ct) => handler.Handle(new SaveProbability(p,item),ct);
    public Task<bool> Delete(Guid p,int id,long revision,CancellationToken ct) => handler.Handle(new DeleteProbability(p,id,revision),ct);
}
