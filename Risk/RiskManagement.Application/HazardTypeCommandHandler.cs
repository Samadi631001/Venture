using Epc.Company.Query;
using RiskManagement.Application.Contracts.HazardType;
using RiskManagement.Domain.HazardTypeAgg;
using RiskManagement.Domain.HazardTypeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class HazardTypeCommandHandler(IPositionContext current, IHazardTypeRepository repository, IHazardTypeService service)
    : ICommandHandlerAsync<CreateHazardTypeDto, Result<Guid>>,
      ICommandHandlerAsync<EditHazardTypeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteHazardTypeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateHazardTypeDto command)
    {
        var item = new HazardType
        {
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditHazardTypeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new HazardType
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteHazardTypeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
