using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record GetMyBookingByIdQuery(int BookingId, int UserId) : IRequest<BookingResponse?>;
