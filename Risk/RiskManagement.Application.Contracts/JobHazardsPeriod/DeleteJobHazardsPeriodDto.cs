using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsPeriod;
public record DeleteJobHazardsPeriodDto(
    Guid Guid, long Revision) : ICommand;
