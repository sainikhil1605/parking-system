using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public class TimeSlotQueryHandler(
    ITimeSlotRepository timeSlotRepository) :
    IRequestHandler<GetTimeSlotsQuery, IReadOnlyCollection<TimeSlot>>,
    IRequestHandler<GetTimeSlotByIdQuery, TimeSlot?>
{
    public Task<IReadOnlyCollection<TimeSlot>> Handle(GetTimeSlotsQuery query, CancellationToken cancellationToken)
    {
        return timeSlotRepository.GetAllAsync(cancellationToken);
    }

    public Task<TimeSlot?> Handle(GetTimeSlotByIdQuery query, CancellationToken cancellationToken)
    {
        return timeSlotRepository.GetByIdAsync(query.TimeSlotId, cancellationToken);
    }
}
