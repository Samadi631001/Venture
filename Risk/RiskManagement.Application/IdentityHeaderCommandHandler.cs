using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityHeader;
using RiskManagement.Domain.IdentityHeaderAgg;
using RiskManagement.Domain.IdentityHeaderAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IdentityHeaderCommandHandler(IPositionContext current, IIdentityHeaderRepository repository, IIdentityHeaderService service)
    : ICommandHandlerAsync<CreateIdentityHeaderDto, Result<Guid>>,
      ICommandHandlerAsync<EditIdentityHeaderDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIdentityHeaderDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIdentityHeaderDto command)
    {
        var item = new IdentityHeader
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskDtlFkey = command.RiskDtlFkey,
            RiskHdrFkey = command.RiskHdrFkey,
            LocationType = command.LocationType,
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk?.Trim(),
            Identity = command.Identity?.Trim(),
            Date = command.Date?.Trim(),
            RiskTypeInsideListFkey = command.RiskTypeInsideListFkey?.Trim(),
            RiskTypeInsideListRoykardFkey = command.RiskTypeInsideListRoykardFkey?.Trim(),
            RiskTypeInsideFkey = command.RiskTypeInsideFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIdentityHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new IdentityHeader
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskDtlFkey = command.RiskDtlFkey,
            RiskHdrFkey = command.RiskHdrFkey,
            LocationType = command.LocationType,
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk?.Trim(),
            Identity = command.Identity?.Trim(),
            Date = command.Date?.Trim(),
            RiskTypeInsideListFkey = command.RiskTypeInsideListFkey?.Trim(),
            RiskTypeInsideListRoykardFkey = command.RiskTypeInsideListRoykardFkey?.Trim(),
            RiskTypeInsideFkey = command.RiskTypeInsideFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RiskDtlFkey = candidate.RiskDtlFkey;
        item.RiskHdrFkey = candidate.RiskHdrFkey;
        item.LocationType = candidate.LocationType;
        item.Comment = candidate.Comment;
        item.TimeRisk = candidate.TimeRisk;
        item.Identity = candidate.Identity;
        item.Date = candidate.Date;
        item.RiskTypeInsideListFkey = candidate.RiskTypeInsideListFkey;
        item.RiskTypeInsideListRoykardFkey = candidate.RiskTypeInsideListRoykardFkey;
        item.RiskTypeInsideFkey = candidate.RiskTypeInsideFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteIdentityHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
