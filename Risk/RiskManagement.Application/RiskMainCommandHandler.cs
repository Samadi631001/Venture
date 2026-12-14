using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMain;
using RiskManagement.Domain.RiskMainAgg;
using RiskManagement.Domain.RiskMainAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskMainCommandHandler(IPositionContext current, IRiskMainRepository repository, IRiskMainService service)
    : ICommandHandlerAsync<CreateRiskMainDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskMainDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskMainDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskMainDto command)
    {
        var item = new RiskMain
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskFormsFkey = command.RiskFormsFkey,
            Date = command.Date?.Trim(),
            PType = command.PType,
            GroupDesc = command.GroupDesc?.Trim(),
            Desc = command.Desc?.Trim(),
            Payamad1 = command.Payamad1?.Trim(),
            Payamad2 = command.Payamad2?.Trim(),
            Payamad3 = command.Payamad3?.Trim(),
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk,
            LocationType = command.LocationType,
            Identity = command.Identity,
            RiskTypeInsideFkey = command.RiskTypeInsideFkey,
            RiskTypeFkey = command.RiskTypeFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskMainDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskMain
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskFormsFkey = command.RiskFormsFkey,
            Date = command.Date?.Trim(),
            PType = command.PType,
            GroupDesc = command.GroupDesc?.Trim(),
            Desc = command.Desc?.Trim(),
            Payamad1 = command.Payamad1?.Trim(),
            Payamad2 = command.Payamad2?.Trim(),
            Payamad3 = command.Payamad3?.Trim(),
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk,
            LocationType = command.LocationType,
            Identity = command.Identity,
            RiskTypeInsideFkey = command.RiskTypeInsideFkey,
            RiskTypeFkey = command.RiskTypeFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RiskFormsFkey = candidate.RiskFormsFkey;
        item.Date = candidate.Date;
        item.PType = candidate.PType;
        item.GroupDesc = candidate.GroupDesc;
        item.Desc = candidate.Desc;
        item.Payamad1 = candidate.Payamad1;
        item.Payamad2 = candidate.Payamad2;
        item.Payamad3 = candidate.Payamad3;
        item.Comment = candidate.Comment;
        item.TimeRisk = candidate.TimeRisk;
        item.LocationType = candidate.LocationType;
        item.Identity = candidate.Identity;
        item.RiskTypeInsideFkey = candidate.RiskTypeInsideFkey;
        item.RiskTypeFkey = candidate.RiskTypeFkey;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskMainDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
