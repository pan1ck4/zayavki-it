namespace ZayavkiIT;

internal static partial class TicketConsole
{
    static partial void AddCreate(List<MenuAction> menu, TicketStore store)
    {
        menu.Add(new MenuAction("Создать заявку", () => Create(store)));
    }

    private static void Create(TicketStore store)
    {
        Console.WriteLine("Доступное оборудование");
        foreach (var device in Catalog.Devices.Where(d => d.Active))
        {
            Console.WriteLine($"{device.Tag}  ауд. {device.Room}  {device.Description}");
        }
        Console.Write("Инвентарный номер: ");
        var tag = Console.ReadLine()?.Trim();
        var equipment = Catalog.Devices.SingleOrDefault(d =>
            d.Active && string.Equals(d.Tag, tag, StringComparison.OrdinalIgnoreCase));
        if (equipment is null)
        {
            Console.WriteLine("Активное оборудование с таким номером не найдено.");
            return;
        }

        for (var index = 0; index < Catalog.Categories.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {Catalog.Categories[index]}");
        }
        Console.Write("Категория: ");
        if (!int.TryParse(Console.ReadLine(), out var category) || category < 1 || category > Catalog.Categories.Count)
        {
            Console.WriteLine("Выберите категорию из списка.");
            return;
        }
        Console.Write("Описание неисправности: ");
        var description = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(description) || description.Length > 500)
        {
            Console.WriteLine("Введите описание длиной от 1 до 500 символов.");
            return;
        }
        var ticket = store.Add(equipment, Catalog.Categories[category - 1], description);
        Console.WriteLine($"Создана заявка {ticket.Number}. Статус «{ticket.Status}».");
    }
}
