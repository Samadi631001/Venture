using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationOfficeVenture;
using RiskManagement.Domain.RelationOfficeVentureAgg;
using RiskManagement.Domain.RelationOfficeVentureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RelationOfficeVentureCommandHandler(IPositionContext current, IRelationOfficeVentureRepository repository, IRelationOfficeVentureService service)
    : ICommandHandlerAsync<CreateRelationOfficeVentureDto, Result<Guid>>,
      ICommandHandlerAsync<EditRelationOfficeVentureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRelationOfficeVentureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRelationOfficeVentureDto command)
    {
        var item = new RelationOfficeVenture
        {
            PositionGuid = current.PositionGuid,
            RelationPersVentureFkey = command.RelationPersVentureFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRelationOfficeVentureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RelationOfficeVenture
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            RelationPersVentureFkey = command.RelationPersVentureFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RelationPersVentureFkey = candidate.RelationPersVentureFkey;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRelationOfficeVentureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
