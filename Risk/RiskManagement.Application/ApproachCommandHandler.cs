using Epc.Company.Query;
using RiskManagement.Application.Contracts.Approach;
using RiskManagement.Domain.ApproachAgg;
using RiskManagement.Domain.ApproachAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ApproachCommandHandler(IPositionContext current, IApproachRepository repository, IApproachService service)
    : ICommandHandlerAsync<CreateApproachDto, Result<Guid>>,
      ICommandHandlerAsync<EditApproachDto, Result<bool>>,
      ICommandHandlerAsync<DeleteApproachDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateApproachDto command)
    {
        var item = new Approach
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            PType = command.PType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditApproachDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Approach
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            PType = command.PType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.PType = candidate.PType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteApproachDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
