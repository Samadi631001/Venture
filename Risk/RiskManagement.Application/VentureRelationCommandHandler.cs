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
        var item = new VentureRelation(current.UserGuid, current.PositionGuid)
        {
            RelationName = command.RelationName?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureRelationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureRelation(current.UserGuid, current.PositionGuid)
        {
            RelationName = command.RelationName?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureRelationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
