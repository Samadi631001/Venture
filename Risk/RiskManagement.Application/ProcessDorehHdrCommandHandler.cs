using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessDorehHdr;
using RiskManagement.Domain.ProcessDorehHdrAgg;
using RiskManagement.Domain.ProcessDorehHdrAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ProcessDorehHdrCommandHandler(IPositionContext current, IProcessDorehHdrRepository repository, IProcessDorehHdrService service)
    : ICommandHandlerAsync<CreateProcessDorehHdrDto, Result<Guid>>,
      ICommandHandlerAsync<EditProcessDorehHdrDto, Result<bool>>,
      ICommandHandlerAsync<DeleteProcessDorehHdrDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateProcessDorehHdrDto command)
    {
        var item = new ProcessDorehHdr
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            TblFormsFkey = command.TblFormsFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditProcessDorehHdrDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ProcessDorehHdr
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            TblFormsFkey = command.TblFormsFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.TblFormsFkey = candidate.TblFormsFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteProcessDorehHdrDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
