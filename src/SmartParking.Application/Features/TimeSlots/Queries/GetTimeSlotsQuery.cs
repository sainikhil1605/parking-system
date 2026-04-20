using MediatR;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public record GetTimeSlotsQuery() : IRequest<IReadOnlyCollection<TimeSlot>>;
