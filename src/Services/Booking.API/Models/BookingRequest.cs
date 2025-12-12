using System;
using System.ComponentModel.DataAnnotations;

namespace Booking.API.Models;

public class BookingRequest
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int SessionId { get; set; }

    [Required]
    public List<SeatSelection> SelectedSeats { get; set; }

    public string PromoCode { get; set; }
}

public class SeatSelection
{
    [Required]
    public int SeatId { get; set; }

    [Required]
    public int RowNumber { get; set; }

    [Required]
    public int SeatNumber { get; set; }
}
