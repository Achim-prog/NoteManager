using NoteManager.Models;
using NoteManager.Repositories;

namespace NoteManager.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repository;

        public NoteService(INoteRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Note>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<Note?> GetByIdAsync(Guid id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<Note> CreateAsync(Note note)
        {
            // Бизнес-правило: заголовок обязателен
            if (string.IsNullOrWhiteSpace(note.Title))
                throw new ArgumentException("Заголовок заметки обязателен.");

            await _repository.AddAsync(note);
            return note;
        }

        public async Task<bool> UpdateAsync(Guid id, Note note)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null)
                return false;

            note.Id = id; // Сохраняем оригинальный ID
            await _repository.UpdateAsync(note);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null)
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}