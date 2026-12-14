namespace RiskManagement.Domain.VentureRelationAgg.Service;
public interface IVentureRelationService
{
    Task<bool> IsValidAsync(VentureRelation item);
}
