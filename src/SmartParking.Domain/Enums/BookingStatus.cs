namespace SmartParking.Domain.Enums;

public enum BookingStatus
{
    PendingPayment = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Completed = 4,
    Cancelled = 5,
    Expired = 6,
    NoShow = 7,
    Refunded = 8
}
