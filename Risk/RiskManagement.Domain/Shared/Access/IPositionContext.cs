namespace RiskManagement;
public interface IPositionContext
{
    Guid PositionGuid { get; }
    ValueTask<bool> IsGrantedAsync(IReadOnlyList<string> anyOf, CancellationToken cancellationToken = default) => ValueTask.FromResult(false);
    Guid UserGuid { get; }
}
