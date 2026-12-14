using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HazardType;
public record DeleteHazardTypeDto(
    Guid Guid, long Revision) : ICommand;
