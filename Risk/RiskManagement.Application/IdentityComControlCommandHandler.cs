using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComControl;
using RiskManagement.Domain.IdentityComControlAgg;
using RiskManagement.Domain.IdentityComControlAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IdentityComControlCommandHandler(IPositionContext current, IIdentityComControlRepository repository, IIdentityComControlService service)
    : ICommandHandlerAsync<CreateIdentityComControlDto, Result<Guid>>,
      ICommandHandlerAsync<EditIdentityComControlDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIdentityComControlDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIdentityComControlDto command)
    {
        var item = new IdentityComControl
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            IdentityHdrFkey = command.IdentityHdrFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIdentityComControlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new IdentityComControl
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            IdentityHdrFkey = command.IdentityHdrFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.IdentityHdrFkey = candidate.IdentityHdrFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteIdentityComControlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
