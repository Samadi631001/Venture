namespace RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
public record GradeRiskMatrixDto(Guid Guid, Guid ProbabilityGuid, string Probability,
    Guid ConsequenceGuid, string Consequence, Guid ForceRiskGuid, string? ForceRisk, string? Abbreviation);
