using TechSupport.Models;

namespace TechSupport.Services;

public class TicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    // Создание обращения
    public Ticket CreateTicket(string title, string desc, string author)
    {
        var t = new Ticket { Id = _nextId++, Title = title, Description = desc, Author = author };
        _tickets.Add(t);
        return t;
    }

    // Просмотр всех
    public IReadOnlyList<Ticket> GetAll() => _tickets;

    // Получить по ID
    public Ticket? GetById(int id) => _tickets.FirstOrDefault(t => t.Id == id);

    // Изменение статуса
    public bool ChangeStatus(int id, TicketStatus status)
    {
        var t = GetById(id);
        if (t == null) return false;
        t.Status = status;
        return true;
    }
}