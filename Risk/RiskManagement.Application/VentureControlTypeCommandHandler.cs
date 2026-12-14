using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlType;
using RiskManagement.Domain.VentureControlTypeAgg;
using RiskManagement.Domain.VentureControlTypeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControlTypeCommandHandler(IPositionContext current, IVentureControlTypeRepository repository, IVentureControlTypeService service)
    : ICommandHandlerAsync<CreateVentureControlTypeDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControlTypeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControlTypeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControlTypeDto command)
    {
        var item = new VentureControlType(current.UserGuid, current.PositionGuid)
        {
            ControlDescription = command.ControlDescription?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControlTypeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControlType(current.UserGuid, current.PositionGuid)
        {
            ControlDescription = command.ControlDescription?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControlTypeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
