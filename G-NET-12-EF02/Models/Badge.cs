using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G_NET_12_EF02.Models;

public enum BadgeTier
{
    Standard,
    VIP
}

[Table("Badges")]
public class Badge
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string BadgeNumber { get; set; } = null!;

    [Required]
    public DateTime IssuedDate { get; set; }

    [Required]
    public BadgeTier Tier { get; set; }

    public int AttendeeId { get; set; }

    [ForeignKey(nameof(AttendeeId))]
    public Attendee Attendee { get; set; } = null!;
}
