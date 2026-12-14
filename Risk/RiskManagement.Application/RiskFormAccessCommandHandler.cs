using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormAccess;
using RiskManagement.Domain.RiskFormAccessAgg;
using RiskManagement.Domain.RiskFormAccessAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskFormAccessCommandHandler(IPositionContext current, IRiskFormAccessRepository repository, IRiskFormAccessService service)
    : ICommandHandlerAsync<CreateRiskFormAccessDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskFormAccessDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskFormAccessDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskFormAccessDto command)
    {
        var item = new RiskFormAccess
        {
            PositionGuid = current.PositionGuid,
            RiskFormsFkey = command.RiskFormsFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskFormAccessDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskFormAccess
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            RiskFormsFkey = command.RiskFormsFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RiskFormsFkey = candidate.RiskFormsFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskFormAccessDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
