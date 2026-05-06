namespace G_NET_12_EF02.Models;

public class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? CompanyName { get; set; }
    public bool IsVerified { get; set; }

    public OrganizerProfile? Profile { get; set; }
    public ICollection<Event> Events { get; set; } = [];
}
