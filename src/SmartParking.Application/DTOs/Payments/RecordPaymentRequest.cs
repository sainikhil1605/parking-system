using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Payments;

public class RecordPaymentRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int BookingId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [MaxLength(100)]
    public string TransactionReference { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Provider { get; set; } = "Manual";
}
