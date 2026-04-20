using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record GetMyBookingsQuery(int UserId) : IRequest<IReadOnlyCollection<BookingResponse>>;
