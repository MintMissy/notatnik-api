using Microsoft.EntityFrameworkCore;
using notatnik_api.Data;
using notatnik_api.Models;

namespace notatnik_api.Services;

public class NotesService : INotesService
{
    private readonly ApplicationDbContext _context;

    public NotesService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Note>> GetAllAsync(string userId)
    {
        return await _context.Notes
            .Where(n => n.UserId == userId)
            .ToListAsync();
    }

    public async Task<Note?> GetByIdAsync(int id, string userId)
    {
        return await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
    }

    public async Task<Note> CreateAsync(Note note)
    {
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<(UpdateResult Result, Note? Note)> UpdateAsync(Note note)
    {
        var existingNote = await _context.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == note.Id);

        if (existingNote == null)
        {
            return (UpdateResult.NotFound, null);
        }

        if (existingNote.UserId != note.UserId)
        {
            return (UpdateResult.Forbidden, null);
        }

        var noteToUpdate = await _context.Notes.FindAsync(note.Id);
        if (noteToUpdate == null)
        {
            return (UpdateResult.NotFound, null);
        }

        noteToUpdate.Content = note.Content;
        await _context.SaveChangesAsync();
        return (UpdateResult.Success, noteToUpdate);
    }

    public async Task<UpdateResult> DeleteAsync(int id, string userId)
    {
        var note = await _context.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note == null)
        {
            return UpdateResult.NotFound;
        }

        if (note.UserId != userId)
        {
            return UpdateResult.Forbidden;
        }

        var noteToDelete = await _context.Notes.FindAsync(id);
        if (noteToDelete == null)
        {
            return UpdateResult.NotFound;
        }

        _context.Notes.Remove(noteToDelete);
        await _context.SaveChangesAsync();
        return UpdateResult.Success;
    }
}

