namespace RiskManagement.Domain.RelationPersVentureAgg.Service;
public interface IRelationPersVentureService
{
    Task<bool> IsValidAsync(RelationPersVenture item);
}
