namespace RiskManagement;
public record SaveProbability(Guid Position, Probability Item);
public record DeleteProbability(Guid Position, int Id, long Revision);
