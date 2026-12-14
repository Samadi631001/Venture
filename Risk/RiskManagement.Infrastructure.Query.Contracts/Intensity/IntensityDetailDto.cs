namespace RiskManagement.Infrastructure.Query.Contracts.Intensity;
public record IntensityDetailDto(int Id, Guid Guid, long Revision, int? IntensityFactor, string? IntensityTitle, string? IntensityRange, int? VentureColumnNameId, short? VentureType);
