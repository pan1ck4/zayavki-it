namespace ZayavkiIT;

internal static partial class TicketConsole
{
    static partial void AddQueue(List<MenuAction> menu, TicketStore store)
    {
        menu.Add(new MenuAction("Посмотреть очередь", () => ShowQueue(store)));
    }

    private static void ShowQueue(TicketStore store)
    {
        Console.Write("Статус [Enter — все, 1 — Новая, 2 — Назначена]: ");
        var filter = Console.ReadLine()?.Trim();
        if (filter is null)
        {
            return;
        }
        if (filter is not ("" or "1" or "2"))
        {
            Console.WriteLine("Укажите 1, 2 или оставьте поле пустым.");
            return;
        }
        Console.Write("Инвентарный номер [Enter — все]: ");
        var tag = Console.ReadLine()?.Trim();
        if (tag is null)
        {
            return;
        }
        var matches = store.List().Where(t => tag.Length == 0 ||
            t.EquipmentTag.Equals(tag, StringComparison.OrdinalIgnoreCase));
        matches = filter switch
        {
            "1" => matches.Where(t => t.AssignedEngineer is null),
            "2" => matches.Where(t => t.AssignedEngineer is not null),
            _ => matches
        };
        var tickets = matches.OrderByDescending(t => t.CreatedUtc).ThenByDescending(t => t.Id).ToArray();
        Console.WriteLine($"Найдено: {tickets.Length}");
        foreach (var ticket in tickets)
        {
            Console.WriteLine(
                $"{ticket.Number} | ауд. {ticket.Room} | {ticket.EquipmentTag} | {ticket.Category} | " +
                $"{ticket.Status} | инженер {ticket.AssignedEngineer ?? "—"} | {ticket.CreatedUtc.ToLocalTime():dd.MM.yyyy HH:mm}");
        }
    }
}
