namespace SmartParking.Application.DTOs.EntryExit;

public record EntryExitResponse(
    int LogId,
    int BookingId,
    DateTime? EntryTime,
    DateTime? ExitTime,
    decimal DurationHours,
    decimal ExtraCharges);
