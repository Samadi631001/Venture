using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvFeatureAndEffectsHdrCommandHandler(IPositionContext current, IEnvFeatureAndEffectsHdrRepository repository, IEnvFeatureAndEffectsHdrService service)
    : ICommandHandlerAsync<CreateEnvFeatureAndEffectsHdrDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvFeatureAndEffectsHdrDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvFeatureAndEffectsHdrDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvFeatureAndEffectsHdrDto command)
    {
        var item = new EnvFeatureAndEffectsHdr
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            Year = command.Year,
            ProcessLevelFkey = command.ProcessLevelFkey,
            Ptype = command.Ptype,
            TypeSend = command.TypeSend,
            FormNumber = command.FormNumber?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvFeatureAndEffectsHdrDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvFeatureAndEffectsHdr
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            Year = command.Year,
            ProcessLevelFkey = command.ProcessLevelFkey,
            Ptype = command.Ptype,
            TypeSend = command.TypeSend,
            FormNumber = command.FormNumber?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Date = candidate.Date;
        item.Year = candidate.Year;
        item.ProcessLevelFkey = candidate.ProcessLevelFkey;
        item.Ptype = candidate.Ptype;
        item.TypeSend = candidate.TypeSend;
        item.FormNumber = candidate.FormNumber;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvFeatureAndEffectsHdrDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
