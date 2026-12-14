using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskTypeInside;
using RiskManagement.Domain.RiskTypeInsideAgg;
using RiskManagement.Domain.RiskTypeInsideAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskTypeInsideCommandHandler(IPositionContext current, IRiskTypeInsideRepository repository, IRiskTypeInsideService service)
    : ICommandHandlerAsync<CreateRiskTypeInsideDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskTypeInsideDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskTypeInsideDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskTypeInsideDto command)
    {
        var item = new RiskTypeInside
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Type = command.Type,
            RiskGroupName = command.RiskGroupName?.Trim(),
            Comment1 = command.Comment1?.Trim(),
            Comment2 = command.Comment2?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskTypeInsideDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskTypeInside
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Type = command.Type,
            RiskGroupName = command.RiskGroupName?.Trim(),
            Comment1 = command.Comment1?.Trim(),
            Comment2 = command.Comment2?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.Type = candidate.Type;
        item.RiskGroupName = candidate.RiskGroupName;
        item.Comment1 = candidate.Comment1;
        item.Comment2 = candidate.Comment2;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskTypeInsideDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
