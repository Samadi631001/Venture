using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.CompatibilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class CompatibilityCommandHandler(IPositionContext current, ICompatibilityRepository repository, ICompatibilityService service)
    : ICommandHandlerAsync<CreateCompatibilityDto, Result<Guid>>,
      ICommandHandlerAsync<EditCompatibilityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteCompatibilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateCompatibilityDto command)
    {
        var item = new Compatibility
        {
            PositionGuid = current.PositionGuid,
            CompatibilityDesc = command.CompatibilityDesc?.Trim(),
            CompatibilityNo = command.CompatibilityNo,
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditCompatibilityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Compatibility
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CompatibilityDesc = command.CompatibilityDesc?.Trim(),
            CompatibilityNo = command.CompatibilityNo,
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.CompatibilityDesc = candidate.CompatibilityDesc;
        item.CompatibilityNo = candidate.CompatibilityNo;
        item.VentureColumnNameId = candidate.VentureColumnNameId;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteCompatibilityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
