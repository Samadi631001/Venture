using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.FlwProcessBox;
public record DeleteFlwProcessBoxDto(
    Guid Guid, long Revision) : ICommand;
