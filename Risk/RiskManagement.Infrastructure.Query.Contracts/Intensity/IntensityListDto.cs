namespace RiskManagement.Infrastructure.Query.Contracts.Intensity;
public record IntensityListDto(int Id, Guid Guid, long Revision, int? IntensityFactor, string? IntensityTitle, string? IntensityRange, int? VentureColumnNameId, short? VentureType);
