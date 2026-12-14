namespace RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
public record DominoAffectListDto(int Id, Guid Guid, long Revision, string? Title, int? Score, short? VentureType);
