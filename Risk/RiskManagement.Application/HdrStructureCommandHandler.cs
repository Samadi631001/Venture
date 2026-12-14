using Epc.Company.Query;
using RiskManagement.Application.Contracts.HdrStructure;
using RiskManagement.Domain.HdrStructureAgg;
using RiskManagement.Domain.HdrStructureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class HdrStructureCommandHandler(IPositionContext current, IHdrStructureRepository repository, IHdrStructureService service)
    : ICommandHandlerAsync<CreateHdrStructureDto, Result<Guid>>,
      ICommandHandlerAsync<EditHdrStructureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteHdrStructureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateHdrStructureDto command)
    {
        var item = new HdrStructure
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Seprator = command.Seprator?.Trim(),
            FileType = command.FileType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditHdrStructureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new HdrStructure
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Seprator = command.Seprator?.Trim(),
            FileType = command.FileType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.Seprator = candidate.Seprator;
        item.FileType = candidate.FileType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteHdrStructureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
