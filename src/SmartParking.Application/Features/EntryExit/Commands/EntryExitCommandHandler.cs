using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.EntryExit;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.EntryExit;

public class EntryExitCommandHandler(
    IBookingRepository bookingRepository,
    IEntryExitLogRepository entryExitLogRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CheckInCommand, EntryExitResponse>,
    IRequestHandler<CheckOutCommand, EntryExitResponse>
{
    public async Task<EntryExitResponse> Handle(CheckInCommand command, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetWithEntryExitAsync(command.Request.BookingId, cancellationToken);
        if (booking is null)
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException("Only confirmed bookings can be checked in.");
        }

        var log = booking.EntryExitLog ?? new EntryExitLog { BookingId = booking.BookingId };
        log.EntryTime = DateTime.UtcNow;
        log.CheckedInByUserId = command.PerformedByUserId;

        if (booking.EntryExitLog is null)
        {
            await entryExitLogRepository.AddAsync(log, cancellationToken);
        }

        booking.Status = BookingStatus.CheckedIn;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(log);
    }

    public async Task<EntryExitResponse> Handle(CheckOutCommand command, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetWithEntryExitAndTimeSlotAsync(command.Request.BookingId, cancellationToken);
        if (booking is null || booking.EntryExitLog is null)
        {
            throw new InvalidOperationException("Booking entry record not found.");
        }

        if (booking.Status != BookingStatus.CheckedIn)
        {
            throw new InvalidOperationException("Only checked-in bookings can be checked out.");
        }

        booking.EntryExitLog.ExitTime = DateTime.UtcNow;
        booking.EntryExitLog.CheckedOutByUserId = command.PerformedByUserId;
        booking.EntryExitLog.DurationHours = (decimal)((booking.EntryExitLog.ExitTime.Value - booking.EntryExitLog.EntryTime!.Value).TotalHours);

        var bookedHours = (decimal)(booking.TimeSlot!.EndTime - booking.TimeSlot.StartTime).TotalHours;
        booking.EntryExitLog.ExtraCharges = booking.EntryExitLog.DurationHours > bookedHours
            ? Math.Round((booking.EntryExitLog.DurationHours - bookedHours) * 7.5m, 2)
            : 0;

        booking.Status = BookingStatus.Completed;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(booking.EntryExitLog);
    }

    private static EntryExitResponse Map(EntryExitLog log) =>
        new(log.LogId, log.BookingId, log.EntryTime, log.ExitTime, log.DurationHours, log.ExtraCharges);
}
