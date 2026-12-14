using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvActivity;
using RiskManagement.Domain.EnvActivityAgg;
using RiskManagement.Domain.EnvActivityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvActivityCommandHandler(IPositionContext current, IEnvActivityRepository repository, IEnvActivityService service)
    : ICommandHandlerAsync<CreateEnvActivityDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvActivityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvActivityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvActivityDto command)
    {
        var item = new EnvActivity
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Exception = command.Exception,
            Ptype = command.Ptype
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvActivityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvActivity
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Exception = command.Exception,
            Ptype = command.Ptype
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.Exception = candidate.Exception;
        item.Ptype = candidate.Ptype;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvActivityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
