namespace RiskManagement.Domain.RelationOfficeVentureAgg.Service;
public interface IRelationOfficeVentureService
{
    Task<bool> IsValidAsync(RelationOfficeVenture item);
}
