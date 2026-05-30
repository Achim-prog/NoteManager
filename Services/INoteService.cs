using NoteManager.Models;

namespace NoteManager.Services
{
    public interface INoteService
    {
        Task<List<Note>> GetAllAsync();
        Task<Note?> GetByIdAsync(Guid id);
        Task<Note> CreateAsync(Note note);
        Task<bool> UpdateAsync(Guid id, Note note);
        Task<bool> DeleteAsync(Guid id);
    }
}