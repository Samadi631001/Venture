using RiskManagement.Domain.VentureAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureResponseAgg;

public class VentureResponse : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureResponse() { }

    public VentureResponse(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureResponse values)
    {
        ResponseDescription = values.ResponseDescription;
        ResponseType = values.ResponseType;
        Modified(creator);
    }

    public string? ResponseDescription { get; set; }
    public short? ResponseType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<Venture> Ventures { get; set; } = [];
}
