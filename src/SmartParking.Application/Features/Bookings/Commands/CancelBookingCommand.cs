using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record CancelBookingCommand(
    [property: Range(1, int.MaxValue)] int BookingId,
    [property: Range(1, int.MaxValue)] int UserId) : IRequest<BookingResponse>;
