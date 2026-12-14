using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
using RiskManagement.Domain.VentureControlStatusAgg;
using RiskManagement.Domain.VentureControlStatusAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControlStatusCommandHandler(IPositionContext current, IVentureControlStatusRepository repository, IVentureControlStatusService service)
    : ICommandHandlerAsync<CreateVentureControlStatusDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControlStatusDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControlStatusDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControlStatusDto command)
    {
        var item = new VentureControlStatus(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControlStatusDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControlStatus(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControlStatusDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
