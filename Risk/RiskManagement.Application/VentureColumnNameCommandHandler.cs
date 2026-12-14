using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumnName;
using RiskManagement.Domain.VentureColumnNameAgg;
using RiskManagement.Domain.VentureColumnNameAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureColumnNameCommandHandler(IPositionContext current, IVentureColumnNameRepository repository, IVentureColumnNameService service)
    : ICommandHandlerAsync<CreateVentureColumnNameDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureColumnNameDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureColumnNameDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureColumnNameDto command)
    {
        var item = new VentureColumnName
        {
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            TblFormsId = command.TblFormsId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureColumnNameDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureColumnName
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            TblFormsId = command.TblFormsId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        item.TblFormsId = candidate.TblFormsId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureColumnNameDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
