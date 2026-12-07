namespace ZayavkiIT;

internal static partial class TicketConsole
{
    static partial void AddAssignment(List<MenuAction> menu, TicketStore store)
    {
        menu.Add(new MenuAction("Назначить инженера", () => AssignEngineer(store)));
    }

    private static void AssignEngineer(TicketStore store)
    {
        Console.Write("Номер заявки (например, IT-0001): ");
        var number = Console.ReadLine()?.Trim();
        var ticket = store.List().SingleOrDefault(t =>
            t.Number.Equals(number, StringComparison.OrdinalIgnoreCase));
        if (ticket is null)
        {
            Console.WriteLine("Заявка не найдена.");
            return;
        }
        foreach (var candidate in Catalog.Engineers)
        {
            Console.WriteLine($"{candidate.Code}  {candidate.Name}");
        }
        Console.Write("Код инженера: ");
        var code = Console.ReadLine()?.Trim();
        var engineer = Catalog.Engineers.SingleOrDefault(e =>
            e.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (engineer is null)
        {
            Console.WriteLine("Инженера с таким кодом нет в списке.");
            return;
        }
        if (ticket.AssignedEngineer == engineer.Code)
        {
            Console.WriteLine($"{ticket.Number} уже назначена инженеру {engineer.Code}.");
            return;
        }
        var reason = "Первичное назначение";
        if (ticket.AssignedEngineer is not null)
        {
            Console.Write("Причина переназначения: ");
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) || input.Length > 500)
            {
                Console.WriteLine("Укажите причину длиной от 1 до 500 символов.");
                return;
            }
            reason = input;
        }
        var updated = store.Assign(ticket.Id, ticket.Version, engineer.Code, reason);
        Console.WriteLine(updated is null
            ? "Заявка изменилась во время ввода. Откройте её заново."
            : $"{updated.Number} назначена инженеру {updated.AssignedEngineer}. Статус «{updated.Status}».");
    }
}
