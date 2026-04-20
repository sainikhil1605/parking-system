using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Admin;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public record UpdateTimeSlotCommand(
    [property: Range(1, int.MaxValue)] int TimeSlotId,
    [property: Required] UpdateTimeSlotRequest Request) : IRequest<TimeSlot>;
