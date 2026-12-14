using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalMeasurement;
using RiskManagement.Domain.EnvironmentalMeasurementAgg;
using RiskManagement.Domain.EnvironmentalMeasurementAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalMeasurementCommandHandler(IPositionContext current, IEnvironmentalMeasurementRepository repository, IEnvironmentalMeasurementService service)
    : ICommandHandlerAsync<CreateEnvironmentalMeasurementDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalMeasurementDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalMeasurementDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalMeasurementDto command)
    {
        var item = new EnvironmentalMeasurement(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalParameterId = command.EnvironmentalParameterId,
            ParameterQtyFeatureEffectsId = command.ParameterQtyFeatureEffectsId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            Amount = command.Amount,
            EnvironmentalParameterGuid = command.EnvironmentalParameterGuid?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalMeasurementDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalMeasurement(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalParameterId = command.EnvironmentalParameterId,
            ParameterQtyFeatureEffectsId = command.ParameterQtyFeatureEffectsId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            Amount = command.Amount,
            EnvironmentalParameterGuid = command.EnvironmentalParameterGuid?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalMeasurementDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
