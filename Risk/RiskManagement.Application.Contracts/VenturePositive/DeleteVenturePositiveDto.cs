using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VenturePositive;
public record DeleteVenturePositiveDto(
    Guid Guid, long Revision) : ICommand;
