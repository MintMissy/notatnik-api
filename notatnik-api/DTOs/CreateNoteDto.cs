using System.ComponentModel.DataAnnotations;

namespace notatnik_api.DTOs;

public class CreateNoteDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}

