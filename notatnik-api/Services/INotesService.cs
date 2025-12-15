using notatnik_api.Models;

namespace notatnik_api.Services;

public enum UpdateResult
{
    Success,
    NotFound,
    Forbidden
}

public interface INotesService
{
    Task<IEnumerable<Note>> GetAllAsync(string userId);
    Task<Note?> GetByIdAsync(int id, string userId);
    Task<Note> CreateAsync(Note note);
    Task<(UpdateResult Result, Note? Note)> UpdateAsync(Note note);
    Task<UpdateResult> DeleteAsync(int id, string userId);
}

