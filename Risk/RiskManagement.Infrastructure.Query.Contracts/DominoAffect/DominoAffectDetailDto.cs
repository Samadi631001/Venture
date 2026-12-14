namespace RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
public record DominoAffectDetailDto(int Id, Guid Guid, long Revision, string? Title, int? Score, short? VentureType);
