using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Payments;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Payments;

public class PaymentCommandHandler(
    IBookingRepository bookingRepository,
    IPaymentRepository paymentRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordPaymentCommand, PaymentResponse>
{
    public async Task<PaymentResponse> Handle(RecordPaymentCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var booking = await bookingRepository.GetWithPaymentAsync(request.BookingId, cancellationToken);
        if (booking is null)
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (booking.Payment is not null && booking.Payment.PaymentStatus == PaymentStatus.Paid)
        {
            throw new InvalidOperationException("Booking is already paid.");
        }

        var payment = booking.Payment ?? new Payment { BookingId = booking.BookingId };
        payment.Amount = request.Amount;
        payment.PaymentStatus = PaymentStatus.Paid;
        payment.PaymentDate = DateTime.UtcNow;
        payment.TransactionReference = string.IsNullOrWhiteSpace(request.TransactionReference)
            ? Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()
            : request.TransactionReference;
        payment.Provider = request.Provider;

        if (booking.Payment is null)
        {
            await paymentRepository.AddAsync(payment, cancellationToken);
        }

        booking.Status = BookingStatus.Confirmed;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PaymentResponse(payment.PaymentId, payment.BookingId, payment.Amount, payment.PaymentStatus, payment.PaymentDate, payment.TransactionReference, payment.Provider);
    }
}
