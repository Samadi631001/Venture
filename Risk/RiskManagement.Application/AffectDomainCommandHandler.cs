using Epc.Company.Query;
using RiskManagement.Application.Contracts.AffectDomain;
using RiskManagement.Domain.AffectDomainAgg;
using RiskManagement.Domain.AffectDomainAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class AffectDomainCommandHandler(IPositionContext current, IAffectDomainRepository repository, IAffectDomainService service)
    : ICommandHandlerAsync<CreateAffectDomainDto, Result<Guid>>,
      ICommandHandlerAsync<EditAffectDomainDto, Result<bool>>,
      ICommandHandlerAsync<DeleteAffectDomainDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateAffectDomainDto command)
    {
        var item = new AffectDomain
        {
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditAffectDomainDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new AffectDomain
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        item.Score = candidate.Score;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteAffectDomainDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
