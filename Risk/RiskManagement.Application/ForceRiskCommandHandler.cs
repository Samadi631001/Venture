using Epc.Company.Query;
using RiskManagement.Application.Contracts.ForceRisk;
using RiskManagement.Domain.ForceRiskAgg;
using RiskManagement.Domain.ForceRiskAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ForceRiskCommandHandler(IPositionContext current, IForceRiskRepository repository, IForceRiskService service)
    : ICommandHandlerAsync<CreateForceRiskDto, Result<Guid>>,
      ICommandHandlerAsync<EditForceRiskDto, Result<bool>>,
      ICommandHandlerAsync<DeleteForceRiskDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateForceRiskDto command)
    {
        var item = new ForceRisk
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Abbreviation = command.Abbreviation?.Trim(),
            ApproachFkey = command.ApproachFkey,
            IsFormIdentity = command.IsFormIdentity
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditForceRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ForceRisk
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Abbreviation = command.Abbreviation?.Trim(),
            ApproachFkey = command.ApproachFkey,
            IsFormIdentity = command.IsFormIdentity
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.Abbreviation = candidate.Abbreviation;
        item.ApproachFkey = candidate.ApproachFkey;
        item.IsFormIdentity = candidate.IsFormIdentity;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteForceRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
