using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessDorehHdr;
public record DeleteProcessDorehHdrDto(
    Guid Guid, long Revision) : ICommand;
