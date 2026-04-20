using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public class TimeSlotCommandHandler(
    ITimeSlotRepository timeSlotRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CreateTimeSlotCommand, TimeSlot>,
    IRequestHandler<UpdateTimeSlotCommand, TimeSlot>,
    IRequestHandler<DeleteTimeSlotCommand, bool>
{
    public async Task<TimeSlot> Handle(CreateTimeSlotCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request.EndTime <= request.StartTime)
        {
            throw new InvalidOperationException("End time must be greater than start time.");
        }

        var exists = await timeSlotRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A time slot with this name already exists.");
        }

        var entity = new TimeSlot
        {
            Name = request.Name,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        await timeSlotRepository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TimeSlot> Handle(UpdateTimeSlotCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request.EndTime <= request.StartTime)
        {
            throw new InvalidOperationException("End time must be greater than start time.");
        }

        var entity = await timeSlotRepository.GetByIdAsync(command.TimeSlotId, cancellationToken);
        if (entity is null)
        {
            throw new InvalidOperationException("Time slot not found.");
        }

        var exists = await timeSlotRepository.ExistsByNameExcludingIdAsync(command.TimeSlotId, request.Name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A time slot with this name already exists.");
        }

        entity.Name = request.Name;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> Handle(DeleteTimeSlotCommand command, CancellationToken cancellationToken)
    {
        var entity = await timeSlotRepository.GetByIdWithBookingsAsync(command.TimeSlotId, cancellationToken);
        if (entity is null)
        {
            throw new InvalidOperationException("Time slot not found.");
        }

        if (entity.Bookings.Any())
        {
            throw new InvalidOperationException("Cannot delete a time slot that is already used by bookings.");
        }

        timeSlotRepository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
