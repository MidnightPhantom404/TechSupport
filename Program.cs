using TechSupport.Models;
using TechSupport.Services;

var service = new TicketService();

while (true)
{
    Console.WriteLine("\n=== ТЕХПОДДЕРЖКА ===");
    Console.WriteLine("1. Создать обращение");
    Console.WriteLine("2. Просмотреть обращения");
    Console.WriteLine("3. Изменить статус");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            Console.Write("Тема: ");
            var title = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(title)) { Console.WriteLine("Ошибка: Тема не может быть пустой."); break; }

            Console.Write("Описание: ");
            var desc = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Ваше имя: ");
            var author = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(author)) { Console.WriteLine("Ошибка: Имя не может быть пустым."); break; }

            var ticket = service.CreateTicket(title, desc, author);
            Console.WriteLine($"Успешно! {ticket}");
            break;

        case "2":
            var all = service.GetAll();
            if (all.Count == 0) { Console.WriteLine("Обращений пока нет."); break; }
            foreach (var t in all)
            {
                Console.WriteLine(t);
                Console.WriteLine($"   Описание: {t.Description}");
            }
            break;

        case "3":
            if (service.GetAll().Count == 0) { Console.WriteLine("Сначала создайте хотя бы одно обращение."); break; }

            Console.Write("Введите ID обращения: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Ошибка: ID должен быть числом."); break; }

            var found = service.GetById(id);
            if (found == null) { Console.WriteLine($"Обращение #{id} не найдено."); break; }

            Console.WriteLine($"Текущий статус: {found.Status}");
            Console.WriteLine("1 - Новое (New)");
            Console.WriteLine("2 - В работе (InProgress)");
            Console.WriteLine("3 - Решено (Resolved)");
            Console.WriteLine("4 - Закрыто (Closed)");
            Console.Write("Выберите новый статус (1-4): ");

            if (!int.TryParse(Console.ReadLine(), out var s) || s < 1 || s > 4)
            {
                Console.WriteLine("Ошибка: неверный статус.");
                break;
            }

            service.ChangeStatus(id, (TicketStatus)(s - 1));
            Console.WriteLine("Статус успешно изменен!");
            break;

        case "0":
            Console.WriteLine("До свидания!");
            return;

        default:
            Console.WriteLine("Неверный ввод, попробуйте снова.");
            break;
    }
}