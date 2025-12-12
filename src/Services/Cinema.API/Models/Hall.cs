using System.ComponentModel.DataAnnotations;

namespace Cinema.API.Models;

public class Hall
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    public int Capacity { get; set; }

    [Required]
    public int RowCount { get; set; }

    [Required]
    public int SeatsPerRow { get; set; }

    public string Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<CinemaSession> Sessions { get; set; } = new List<CinemaSession>();
}
