namespace RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsHdr;
public record EnvFeatureAndEffectsHdrDetailDto(int Id, Guid Guid, long Revision, string? Date, int? Year, int? ProcessLevelFkey, short Ptype, short? TypeSend, string? FormNumber, Guid? UnitGuid);
