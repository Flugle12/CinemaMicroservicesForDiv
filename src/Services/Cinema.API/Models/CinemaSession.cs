using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.API.Models;

public class CinemaSession
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey("Hall")]
    public int HallId { get; set; }

    [Required]
    [StringLength(200)]
    public string MovieTitle { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal TicketPrice { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [StringLength(50)]
    public string Genre { get; set; }

    public int AvailableSeats { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Hall Hall { get; set; }
}