using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Booking.API.Models;

public class Ticket
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey("Booking")]
    public int BookingId { get; set; }

    [Required]
    public int SeatId { get; set; }

    [Required]
    public int RowNumber { get; set; }

    [Required]
    public int SeatNumber { get; set; }

    [Required]
    [StringLength(100)]
    public string TicketCode { get; set; } // Уникальный код билета

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Used, Cancelled

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Booking Booking { get; set; }
}