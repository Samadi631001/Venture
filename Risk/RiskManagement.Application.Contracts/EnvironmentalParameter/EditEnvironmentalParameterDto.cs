using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalParameter;

public class EditEnvironmentalParameterDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? Parent { get; set; }
    public int? LevelNo { get; set; }
    public int? Code { get; set; }
    public bool? IsLastLevel { get; set; }
    [MaxLength(100)]
    public string? Title { get; set; }
    public double? Score { get; set; }
    [MaxLength(50)]
    public string? TotalCode { get; set; }
    [MaxLength(200)]
    public string? PollutantTitle { get; set; }
    [MaxLength(25)]
    public string? MeasuringUnit { get; set; }
    [MaxLength(10)]
    public string? AcceptableLimit { get; set; }
}
