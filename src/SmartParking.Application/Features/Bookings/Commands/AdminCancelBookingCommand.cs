using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Bookings;

namespace SmartParking.Application.Features.Bookings;

public record AdminCancelBookingCommand([property: Range(1, int.MaxValue)] int BookingId) : IRequest<BookingResponse>;
