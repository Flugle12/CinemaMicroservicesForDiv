using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.API.Models;

public class Seat
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey("Hall")]
    public int HallId { get; set; }

    [Required]
    public int RowNumber { get; set; }

    [Required]
    public int SeatNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Hall Hall { get; set; }
}