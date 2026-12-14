using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureMerge;
using RiskManagement.Domain.VentureMergeAgg;
using RiskManagement.Domain.VentureMergeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureMergeCommandHandler(IPositionContext current, IVentureMergeRepository repository, IVentureMergeService service)
    : ICommandHandlerAsync<CreateVentureMergeDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureMergeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureMergeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureMergeDto command)
    {
        var item = new VentureMerge
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Fkey = command.Fkey,
            CreationDate = command.CreationDate?.Trim(),
            LastFlwProcBoxFkey = command.LastFlwProcBoxFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureMergeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureMerge
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Fkey = command.Fkey,
            CreationDate = command.CreationDate?.Trim(),
            LastFlwProcBoxFkey = command.LastFlwProcBoxFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureFkey = candidate.VentureFkey;
        item.Fkey = candidate.Fkey;
        item.CreationDate = candidate.CreationDate;
        item.LastFlwProcBoxFkey = candidate.LastFlwProcBoxFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureMergeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
