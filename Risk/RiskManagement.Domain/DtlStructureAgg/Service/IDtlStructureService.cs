namespace RiskManagement.Domain.DtlStructureAgg.Service;
public interface IDtlStructureService
{
    Task<bool> IsValidAsync(DtlStructure item);
}
