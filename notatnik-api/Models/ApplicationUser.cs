using Microsoft.AspNetCore.Identity;

namespace notatnik_api.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}

