using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Bookings;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Bookings;

public class BookingCommandHandler(
    ISlotRepository slotRepository,
    ITimeSlotRepository timeSlotRepository,
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CreateBookingCommand, BookingResponse>,
    IRequestHandler<CancelBookingCommand, BookingResponse>,
    IRequestHandler<AdminCancelBookingCommand, BookingResponse>
{
    public async Task<BookingResponse> Handle(CreateBookingCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var slot = await slotRepository.GetByIdWithLocationAsync(request.SlotId, cancellationToken);
        if (slot is null || !slot.IsActive || !slot.Location!.IsActive)
        {
            throw new InvalidOperationException("Slot is not available.");
        }

        if (slot.VehicleType != request.VehicleType)
        {
            throw new InvalidOperationException("Vehicle type does not match the selected slot.");
        }

        var timeSlot = await timeSlotRepository.GetByIdAsync(request.TimeSlotId, cancellationToken);
        if (timeSlot is null)
        {
            throw new InvalidOperationException("Time slot not found.");
        }

        var hasConflict = await bookingRepository.HasConflictAsync(request.SlotId, request.BookingDate, request.TimeSlotId, cancellationToken);
        if (hasConflict)
        {
            throw new InvalidOperationException("This slot is already booked for the selected date and time slot.");
        }

        var booking = new Booking
        {
            UserId = command.UserId,
            SlotId = request.SlotId,
            TimeSlotId = request.TimeSlotId,
            BookingDate = request.BookingDate,
            Status = BookingStatus.PendingPayment,
            ReferenceCode = $"BK-{Guid.NewGuid():N}"[..12].ToUpperInvariant(),
            TotalAmount = CalculateBasePrice(timeSlot)
        };

        await bookingRepository.AddAsync(booking, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        booking = await bookingRepository.GetDetailedByIdAsync(booking.BookingId, cancellationToken);
        return MapBooking(booking);
    }

    public async Task<BookingResponse> Handle(CancelBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetDetailedForUserAsync(command.BookingId, command.UserId, cancellationToken);
        if (booking is null)
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (booking.Status is BookingStatus.CheckedIn or BookingStatus.Completed)
        {
            throw new InvalidOperationException("Completed or active bookings cannot be cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapBooking(booking);
    }

    public async Task<BookingResponse> Handle(AdminCancelBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetDetailedByIdOrDefaultAsync(command.BookingId, cancellationToken);
        if (booking is null)
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (booking.Status is BookingStatus.CheckedIn or BookingStatus.Completed)
        {
            throw new InvalidOperationException("Completed or active bookings cannot be cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapBooking(booking);
    }

    private static decimal CalculateBasePrice(TimeSlot timeSlot)
    {
        var hours = (decimal)(timeSlot.EndTime - timeSlot.StartTime).TotalHours;
        return Math.Max(hours * 5m, 5m);
    }

    private static BookingResponse MapBooking(Booking booking) =>
        new(
            booking.BookingId,
            booking.ReferenceCode,
            booking.SlotId,
            booking.Slot!.SlotNumber,
            booking.Slot.LocationId,
            booking.Slot.Location!.Name,
            booking.TimeSlotId,
            booking.TimeSlot!.Name,
            booking.BookingDate,
            booking.Status,
            booking.TotalAmount,
            booking.CreatedAt);
}
