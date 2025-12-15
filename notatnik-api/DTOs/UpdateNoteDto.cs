using System.ComponentModel.DataAnnotations;

namespace notatnik_api.DTOs;

public class UpdateNoteDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}

