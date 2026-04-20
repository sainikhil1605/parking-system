using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.EntryExit;

public class CheckOutRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int BookingId { get; set; }
}
