using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record GetAllBookingsQuery() : IRequest<IReadOnlyCollection<BookingResponse>>;
