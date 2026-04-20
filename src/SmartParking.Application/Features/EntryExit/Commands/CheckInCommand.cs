using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.EntryExit;

namespace SmartParking.Application.Features.EntryExit;

public record CheckInCommand(
    [property: Range(1, int.MaxValue)] int PerformedByUserId,
    [property: Required] CheckInRequest Request) : IRequest<EntryExitResponse>;
