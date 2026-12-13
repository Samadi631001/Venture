namespace RiskManagement;
public record SaveRiskType(Guid Position, RiskType Item);
public record DeleteRiskType(Guid Position, int Id, long Revision);
