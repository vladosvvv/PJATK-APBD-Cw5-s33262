using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Reservation
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    public string OrganizerName { get; set; } = null!;

    [Required]
    public string Topic { get; set; } = null!;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [Required]
    public string Status { get; set; } = null!;
}