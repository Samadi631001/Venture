using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibleUnit;
using RiskManagement.Domain.VentureResponsibleUnitAgg;
using RiskManagement.Domain.VentureResponsibleUnitAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureResponsibleUnitCommandHandler(IPositionContext current, IVentureResponsibleUnitRepository repository, IVentureResponsibleUnitService service)
    : ICommandHandlerAsync<CreateVentureResponsibleUnitDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureResponsibleUnitDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureResponsibleUnitDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureResponsibleUnitDto command)
    {
        var item = new VentureResponsibleUnit(current.UserGuid, current.PositionGuid)
        {
            VentureResponsibilityId = command.VentureResponsibilityId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureResponsibleUnitDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureResponsibleUnit(current.UserGuid, current.PositionGuid)
        {
            VentureResponsibilityId = command.VentureResponsibilityId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureResponsibleUnitDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
