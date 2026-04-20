using MediatR;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public record GetTimeSlotByIdQuery(int TimeSlotId) : IRequest<TimeSlot?>;
