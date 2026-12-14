using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliType;
using RiskManagement.Domain.VentureControliTypeAgg;
using RiskManagement.Domain.VentureControliTypeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControliTypeCommandHandler(IPositionContext current, IVentureControliTypeRepository repository, IVentureControliTypeService service)
    : ICommandHandlerAsync<CreateVentureControliTypeDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControliTypeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControliTypeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControliTypeDto command)
    {
        var item = new VentureControliType
        {
            PositionGuid = current.PositionGuid,
            VentureControliDesc = command.VentureControliDesc?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControliTypeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControliType
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            VentureControliDesc = command.VentureControliDesc?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureControliDesc = candidate.VentureControliDesc;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControliTypeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
