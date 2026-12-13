namespace RiskManagement;
public interface IPositionContext
{
    Guid PositionGuid { get; }
    Guid UserGuid { get; }
}
