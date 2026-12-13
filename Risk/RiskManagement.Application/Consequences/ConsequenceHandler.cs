namespace RiskManagement;
public class ConsequenceHandler(IConsequenceRepository repo)
{
    public Task<int?> Handle(SaveConsequence cmd, CancellationToken ct)
    {
        var item = cmd.Item;
        if (cmd.Position == Guid.Empty || string.IsNullOrWhiteSpace(item.Title) || item.Title.Length > 50 ||
            item.LatinDesc?.Length > 50 || item.Comment?.Length > 200 ||
            item.Number is null || item.Id < 0 || (item.Id == 0 ? item.Revision != 0 : item.Revision < 1))
            throw new ArgumentException();
        return repo.Save(cmd.Position, item with { Title = item.Title.Trim() }, ct);
    }
    public Task<bool> Handle(DeleteConsequence cmd, CancellationToken ct) =>
        cmd.Position != Guid.Empty && cmd.Id > 0 && cmd.Revision > 0
            ? repo.Remove(cmd.Position, cmd.Id, cmd.Revision, ct) : throw new ArgumentException();
}
