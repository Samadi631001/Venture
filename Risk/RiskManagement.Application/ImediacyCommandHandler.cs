using Epc.Company.Query;
using RiskManagement.Application.Contracts.Imediacy;
using RiskManagement.Domain.ImediacyAgg;
using RiskManagement.Domain.ImediacyAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ImediacyCommandHandler(IPositionContext current, IImediacyRepository repository, IImediacyService service)
    : ICommandHandlerAsync<CreateImediacyDto, Result<Guid>>,
      ICommandHandlerAsync<EditImediacyDto, Result<bool>>,
      ICommandHandlerAsync<DeleteImediacyDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateImediacyDto command)
    {
        var item = new Imediacy
        {
            PositionGuid = current.PositionGuid,
            ImediacyDesc = command.ImediacyDesc?.Trim(),
            ImediacyNo = command.ImediacyNo,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditImediacyDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Imediacy
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ImediacyDesc = command.ImediacyDesc?.Trim(),
            ImediacyNo = command.ImediacyNo,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ImediacyDesc = candidate.ImediacyDesc;
        item.ImediacyNo = candidate.ImediacyNo;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteImediacyDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
