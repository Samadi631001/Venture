using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureControliAgg;
using RiskManagement.Domain.VentureControliAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureControliService(RiskManagementQueryContext context, IUserManagement users) : IVentureControliService
{
    public async Task<bool> IsValidAsync(VentureControli item)
    {
        if (item.VentureFkey is null) return false;
        if (item.Desc?.Length > 200) return false;
        if (item.Comment?.Length > 2000) return false;
        if (item.Number?.Length > 20) return false;
        if (item.VentureControliStateDesc?.Length > 300) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureRelationList?.Length > 300) return false;
        if (item.DateAction?.Length > 10) return false;
        if (item.LeadUnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.VentureFkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureFkey)) return false;
        if (item.VentureControliStateFkey != null && !await context.Set<Domain.VentureControliStateAgg.VentureControliState>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureControliStateFkey)) return false;
        if (item.VentureControliTypeFkey != null && !await context.Set<Domain.VentureControliTypeAgg.VentureControliType>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureControliTypeFkey)) return false;
        if (item.TblFormsId != null && !await context.Set<Domain.FormDefinitionAgg.FormDefinition>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblFormsId)) return false;
        return true;
    }
}
