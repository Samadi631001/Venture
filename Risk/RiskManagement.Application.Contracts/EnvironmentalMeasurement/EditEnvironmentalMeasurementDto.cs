using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalMeasurement;

public class EditEnvironmentalMeasurementDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? EnvironmentalParameterId { get; set; }
    public int? ParameterQtyFeatureEffectsId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public double? Amount { get; set; }
    [MaxLength(50)]
    public string? EnvironmentalParameterGuid { get; set; }
}
