using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Imediacy;
public record DeleteImediacyDto(
    Guid Guid, long Revision) : ICommand;
