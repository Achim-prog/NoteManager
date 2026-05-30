namespace NoteManager.Models
{
    public class Note
    {
        // Идентификатор заметки
        public Guid Id { get; set; } = Guid.NewGuid();

        // Заголовок заметки
        public string Title { get; set; } = string.Empty;

        // Содержимое заметки
        public string Content { get; set; } = string.Empty;

        // Время создания
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // Приоритет заметки 
        public NotePriority Priority { get; set; } = NotePriority.Normal;
    }
}