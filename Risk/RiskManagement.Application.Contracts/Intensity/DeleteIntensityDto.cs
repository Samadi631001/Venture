using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Intensity;

public class DeleteIntensityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
