using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureCommandHandler(IPositionContext current, IVentureRepository repository, IVentureService service)
    : ICommandHandlerAsync<CreateVentureDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureDto command)
    {
        var item = new Venture(current.UserGuid, current.PositionGuid)
        {
            InternalRiskTypeId = command.InternalRiskTypeId,
            FormNumber = command.FormNumber?.Trim(),
            VentureType = command.VentureType,
            Description = command.Description?.Trim(),
            VentureIdentity = command.VentureIdentity,
            CreationDate = command.CreationDate?.Trim(),
            DateWrite = command.DateWrite?.Trim(),
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId,
            ImpactId = command.ImpactId,
            SendType = command.SendType,
            PeriodId = command.PeriodId,
            VentureResponseId = command.VentureResponseId,
            TopReport = command.TopReport,
            ManageChangeNo = command.ManageChangeNo?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Venture(current.UserGuid, current.PositionGuid)
        {
            InternalRiskTypeId = command.InternalRiskTypeId,
            FormNumber = command.FormNumber?.Trim(),
            VentureType = command.VentureType,
            Description = command.Description?.Trim(),
            VentureIdentity = command.VentureIdentity,
            CreationDate = command.CreationDate?.Trim(),
            DateWrite = command.DateWrite?.Trim(),
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId,
            ImpactId = command.ImpactId,
            SendType = command.SendType,
            PeriodId = command.PeriodId,
            VentureResponseId = command.VentureResponseId,
            TopReport = command.TopReport,
            ManageChangeNo = command.ManageChangeNo?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
