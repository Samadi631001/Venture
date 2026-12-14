namespace RiskManagement.Infrastructure.Query.Contracts.VenturePositive;
public record VenturePositiveDetailDto(int Id, Guid Guid, long Revision, int? VentureFkey, string? Desc, short? VenturePtype, string? CreationDate, int? PositiveRiskTypeInsideId);
