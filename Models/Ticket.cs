namespace TechSupport.Models;

public enum TicketStatus
{
    New,        // Новое
    InProgress, // В работе
    Resolved,   // Решено
    Closed      // Закрыто
}

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Author { get; set; } = "";
    public TicketStatus Status { get; set; } = TicketStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"[#{Id}] {Title} | Автор: {Author} | Статус: {Status} | Создано: {CreatedAt:dd.MM.yyyy HH:mm}";
    }
}