namespace RiskManagement;
public record SaveConsequence(Guid Position, Consequence Item);
public record DeleteConsequence(Guid Position, int Id, long Revision);
