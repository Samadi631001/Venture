using Epc.Company.Query;
using RiskManagement.Application.Contracts.StraImpactItem;
using RiskManagement.Domain.StraImpactItemAgg;
using RiskManagement.Domain.StraImpactItemAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class StraImpactItemCommandHandler(IPositionContext current, IStraImpactItemRepository repository, IStraImpactItemService service)
    : ICommandHandlerAsync<CreateStraImpactItemDto, Result<Guid>>,
      ICommandHandlerAsync<EditStraImpactItemDto, Result<bool>>,
      ICommandHandlerAsync<DeleteStraImpactItemDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateStraImpactItemDto command)
    {
        var item = new StraImpactItem
        {
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditStraImpactItemDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new StraImpactItem
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        item.Score = candidate.Score;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteStraImpactItemDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
