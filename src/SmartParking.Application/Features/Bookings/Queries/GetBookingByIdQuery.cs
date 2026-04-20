using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record GetBookingByIdQuery(int BookingId) : IRequest<BookingResponse?>;
