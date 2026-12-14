using Epc.Company.Query;
using RiskManagement.Application.Contracts.FlwProcessBox;
using RiskManagement.Domain.FlwProcessBoxAgg;
using RiskManagement.Domain.FlwProcessBoxAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class FlwProcessBoxCommandHandler(IPositionContext current, IFlwProcessBoxRepository repository, IFlwProcessBoxService service)
    : ICommandHandlerAsync<CreateFlwProcessBoxDto, Result<Guid>>,
      ICommandHandlerAsync<EditFlwProcessBoxDto, Result<bool>>,
      ICommandHandlerAsync<DeleteFlwProcessBoxDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateFlwProcessBoxDto command)
    {
        var item = new FlwProcessBox
        {
            PositionGuid = current.PositionGuid,
            Desc1 = command.Desc1?.Trim(),
            Desc2 = command.Desc2?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditFlwProcessBoxDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new FlwProcessBox
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc1 = command.Desc1?.Trim(),
            Desc2 = command.Desc2?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc1 = candidate.Desc1;
        item.Desc2 = candidate.Desc2;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteFlwProcessBoxDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
