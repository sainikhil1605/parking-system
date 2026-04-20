using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Admin;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public record CreateTimeSlotCommand([property: Required] CreateTimeSlotRequest Request) : IRequest<TimeSlot>;
