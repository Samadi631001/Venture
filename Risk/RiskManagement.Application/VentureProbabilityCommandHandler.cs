using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.VentureProbabilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureProbabilityCommandHandler(IPositionContext current, IVentureProbabilityRepository repository, IVentureProbabilityService service)
    : ICommandHandlerAsync<CreateVentureProbabilityDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureProbabilityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureProbabilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureProbabilityDto command)
    {
        var item = new VentureProbability
        {
            PositionGuid = current.PositionGuid,
            ProbabilityDesc = command.ProbabilityDesc?.Trim(),
            ProbabilityNo = command.ProbabilityNo,
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureProbabilityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureProbability
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ProbabilityDesc = command.ProbabilityDesc?.Trim(),
            ProbabilityNo = command.ProbabilityNo,
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ProbabilityDesc = candidate.ProbabilityDesc;
        item.ProbabilityNo = candidate.ProbabilityNo;
        item.VentureColumnNameId = candidate.VentureColumnNameId;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureProbabilityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
