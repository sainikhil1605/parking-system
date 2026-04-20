using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Payments;

public record PaymentResponse(
    int PaymentId,
    int BookingId,
    decimal Amount,
    PaymentStatus PaymentStatus,
    DateTime PaymentDate,
    string? TransactionReference,
    string Provider);
