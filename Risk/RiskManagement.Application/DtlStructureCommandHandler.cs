using Epc.Company.Query;
using RiskManagement.Application.Contracts.DtlStructure;
using RiskManagement.Domain.DtlStructureAgg;
using RiskManagement.Domain.DtlStructureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class DtlStructureCommandHandler(IPositionContext current, IDtlStructureRepository repository, IDtlStructureService service)
    : ICommandHandlerAsync<CreateDtlStructureDto, Result<Guid>>,
      ICommandHandlerAsync<EditDtlStructureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteDtlStructureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateDtlStructureDto command)
    {
        var item = new DtlStructure
        {
            PositionGuid = current.PositionGuid,
            HdrStructureFkey = command.HdrStructureFkey,
            Radif = command.Radif,
            LName = command.LName?.Trim(),
            FName = command.FName?.Trim(),
            FldType = command.FldType,
            ColNo = command.ColNo,
            CharCount = command.CharCount,
            StartIndex = command.StartIndex
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditDtlStructureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new DtlStructure
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            HdrStructureFkey = command.HdrStructureFkey,
            Radif = command.Radif,
            LName = command.LName?.Trim(),
            FName = command.FName?.Trim(),
            FldType = command.FldType,
            ColNo = command.ColNo,
            CharCount = command.CharCount,
            StartIndex = command.StartIndex
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.HdrStructureFkey = candidate.HdrStructureFkey;
        item.Radif = candidate.Radif;
        item.LName = candidate.LName;
        item.FName = candidate.FName;
        item.FldType = candidate.FldType;
        item.ColNo = candidate.ColNo;
        item.CharCount = candidate.CharCount;
        item.StartIndex = candidate.StartIndex;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteDtlStructureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
