using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalMeasurement;

public class DeleteEnvironmentalMeasurementDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
