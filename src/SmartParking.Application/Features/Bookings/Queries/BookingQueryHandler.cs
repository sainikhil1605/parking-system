using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Bookings;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Bookings;

public class BookingQueryHandler(
    IBookingRepository bookingRepository) :
    IRequestHandler<GetMyBookingsQuery, IReadOnlyCollection<BookingResponse>>,
    IRequestHandler<GetMyBookingByIdQuery, BookingResponse?>,
    IRequestHandler<GetAllBookingsQuery, IReadOnlyCollection<BookingResponse>>,
    IRequestHandler<GetBookingByIdQuery, BookingResponse?>
{
    public async Task<IReadOnlyCollection<BookingResponse>> Handle(GetMyBookingsQuery query, CancellationToken cancellationToken)
    {
        var bookings = await bookingRepository.GetAllDetailedForUserAsync(query.UserId, cancellationToken);
        return bookings.Select(MapBooking).ToArray();
    }

    public async Task<BookingResponse?> Handle(GetMyBookingByIdQuery query, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetDetailedForUserAsync(query.BookingId, query.UserId, cancellationToken);
        return booking is null ? null : MapBooking(booking);
    }

    public async Task<IReadOnlyCollection<BookingResponse>> Handle(GetAllBookingsQuery query, CancellationToken cancellationToken)
    {
        var bookings = await bookingRepository.GetAllDetailedAsync(cancellationToken);
        return bookings.Select(MapBooking).ToArray();
    }

    public async Task<BookingResponse?> Handle(GetBookingByIdQuery query, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetDetailedByIdOrDefaultAsync(query.BookingId, cancellationToken);
        return booking is null ? null : MapBooking(booking);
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
