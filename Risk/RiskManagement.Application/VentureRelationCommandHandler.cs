using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureRelation;
using RiskManagement.Domain.VentureRelationAgg;
using RiskManagement.Domain.VentureRelationAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureRelationCommandHandler(IPositionContext current, IVentureRelationRepository repository, IVentureRelationService service)
    : ICommandHandlerAsync<CreateVentureRelationDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureRelationDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureRelationDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureRelationDto command)
    {
        var item = new VentureRelation
        {
            PositionGuid = current.PositionGuid,
            VRName = command.VRName?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureRelationDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureRelation
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            VRName = command.VRName?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VRName = candidate.VRName;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureRelationDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
