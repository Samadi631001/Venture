using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliState;
using RiskManagement.Domain.VentureControliStateAgg;
using RiskManagement.Domain.VentureControliStateAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControliStateCommandHandler(IPositionContext current, IVentureControliStateRepository repository, IVentureControliStateService service)
    : ICommandHandlerAsync<CreateVentureControliStateDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControliStateDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControliStateDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControliStateDto command)
    {
        var item = new VentureControliState
        {
            PositionGuid = current.PositionGuid,
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControliStateDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControliState
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Description = candidate.Description;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControliStateDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
