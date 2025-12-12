using System;
using System.ComponentModel.DataAnnotations;

namespace Booking.API.Models;

public class Booking
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int SessionId { get; set; }

    [Required]
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public DateTime? CancellationDate { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Cancelled, Completed

    [Required]
    [Range(0, double.MaxValue)]
    public decimal TotalPrice { get; set; }

    [StringLength(50)]
    public string PromoCode { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Discount { get; set; } = 0;

    // Navigation
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
