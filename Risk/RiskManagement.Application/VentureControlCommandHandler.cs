using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControl;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.VentureControlAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControlCommandHandler(IPositionContext current, IVentureControlRepository repository, IVentureControlService service)
    : ICommandHandlerAsync<CreateVentureControlDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControlDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControlDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControlDto command)
    {
        var item = new VentureControl(current.UserGuid, current.PositionGuid)
        {
            JobHazardId = command.JobHazardId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            VentureId = command.VentureId,
            Description = command.Description?.Trim(),
            Comment = command.Comment?.Trim(),
            VentureControlStatusId = command.VentureControlStatusId,
            Number = command.Number?.Trim(),
            ControlStatusDescription = command.ControlStatusDescription?.Trim(),
            CreationDate = command.CreationDate?.Trim(),
            VentureControlTypeId = command.VentureControlTypeId,
            VentureRelationList = command.VentureRelationList?.Trim(),
            DuplicatedId = command.DuplicatedId,
            ActionDate = command.ActionDate?.Trim(),
            FormDefinitionId = command.FormDefinitionId,
            LeadUnitGuid = command.LeadUnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControlDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControl(current.UserGuid, current.PositionGuid)
        {
            JobHazardId = command.JobHazardId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            VentureId = command.VentureId,
            Description = command.Description?.Trim(),
            Comment = command.Comment?.Trim(),
            VentureControlStatusId = command.VentureControlStatusId,
            Number = command.Number?.Trim(),
            ControlStatusDescription = command.ControlStatusDescription?.Trim(),
            CreationDate = command.CreationDate?.Trim(),
            VentureControlTypeId = command.VentureControlTypeId,
            VentureRelationList = command.VentureRelationList?.Trim(),
            DuplicatedId = command.DuplicatedId,
            ActionDate = command.ActionDate?.Trim(),
            FormDefinitionId = command.FormDefinitionId,
            LeadUnitGuid = command.LeadUnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControlDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
