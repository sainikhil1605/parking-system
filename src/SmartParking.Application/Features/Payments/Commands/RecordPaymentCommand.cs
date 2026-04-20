using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Payments;

namespace SmartParking.Application.Features.Payments;

public record RecordPaymentCommand([property: Required] RecordPaymentRequest Request) : IRequest<PaymentResponse>;
