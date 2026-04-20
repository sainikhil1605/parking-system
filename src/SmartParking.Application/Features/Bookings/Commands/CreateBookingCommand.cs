using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record CreateBookingCommand(
    [property: Range(1, int.MaxValue)] int UserId,
    [property: Required] CreateBookingRequest Request) : IRequest<BookingResponse>;
