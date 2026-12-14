using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationPersVenture;
using RiskManagement.Domain.RelationPersVentureAgg;
using RiskManagement.Domain.RelationPersVentureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RelationPersVentureCommandHandler(IPositionContext current, IRelationPersVentureRepository repository, IRelationPersVentureService service)
    : ICommandHandlerAsync<CreateRelationPersVentureDto, Result<Guid>>,
      ICommandHandlerAsync<DeleteRelationPersVentureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRelationPersVentureDto command)
    {
        var item = new RelationPersVenture
        {
            PositionGuid = current.PositionGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(DeleteRelationPersVentureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
