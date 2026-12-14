using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComManage;
using RiskManagement.Domain.IdentityComManageAgg;
using RiskManagement.Domain.IdentityComManageAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IdentityComManageCommandHandler(IPositionContext current, IIdentityComManageRepository repository, IIdentityComManageService service)
    : ICommandHandlerAsync<CreateIdentityComManageDto, Result<Guid>>,
      ICommandHandlerAsync<EditIdentityComManageDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIdentityComManageDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIdentityComManageDto command)
    {
        var item = new IdentityComManage
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            IdentityHdrFkey = command.IdentityHdrFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIdentityComManageDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new IdentityComManage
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

    public async Task<Result<bool>> Handle(DeleteIdentityComManageDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
