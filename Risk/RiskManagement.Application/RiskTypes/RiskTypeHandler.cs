namespace RiskManagement;
public class RiskTypeHandler(IRiskTypeRepository repo)
{
    public Task<int?> Handle(SaveRiskType cmd, CancellationToken ct)
    {
        var item = cmd.Item;
        if (cmd.Position == Guid.Empty || string.IsNullOrWhiteSpace(item.Title) || item.Title.Length > 300 ||
            item.UnitGuid == Guid.Empty || item.Id < 0 || (item.Id == 0 ? item.Revision != 0 : item.Revision < 1))
            throw new ArgumentException();
        return repo.Save(cmd.Position, item with { Title = item.Title.Trim() }, ct);
    }
    public Task<bool> Handle(DeleteRiskType cmd, CancellationToken ct) =>
        cmd.Position != Guid.Empty && cmd.Id > 0 && cmd.Revision > 0
            ? repo.Remove(cmd.Position, cmd.Id, cmd.Revision, ct) : throw new ArgumentException();
}
