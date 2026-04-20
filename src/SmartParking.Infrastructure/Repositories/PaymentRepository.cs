using SmartParking.Application.Common.Interfaces;
using SmartParking.Domain.Entities;
using SmartParking.Infrastructure.Persistence;

namespace SmartParking.Infrastructure.Repositories;

public class PaymentRepository(AppDbContext dbContext) : IPaymentRepository
{
    public Task AddAsync(Payment payment, CancellationToken cancellationToken = default) =>
        dbContext.Payments.AddAsync(payment, cancellationToken).AsTask();
}
