using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlDetail;
public record DeleteControlDetailDto(
    Guid Guid, long Revision) : ICommand;
