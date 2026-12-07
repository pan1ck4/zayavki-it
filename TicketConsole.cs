namespace ZayavkiIT;

internal sealed record MenuAction(string Name, Action Run);

internal static partial class TicketConsole
{
    static partial void AddCreate(List<MenuAction> menu, TicketStore store);
    static partial void AddQueue(List<MenuAction> menu, TicketStore store);
    static partial void AddAssignment(List<MenuAction> menu, TicketStore store);

    public static void Run(TicketStore store)
    {
        var actions = new List<MenuAction>();
        AddCreate(actions, store);
        AddQueue(actions, store);
        AddAssignment(actions, store);

        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            RunNumbered(actions);
            return;
        }

        RunKeyboard(actions);
    }

    private static void RunNumbered(List<MenuAction> actions)
    {
        while (true)
        {
            Console.WriteLine("\nЗаявки ИТ | Главное меню");
            for (var index = 0; index < actions.Count; index++)
            {
                Console.WriteLine($"{index + 1}. {actions[index].Name}");
            }
            Console.Write("0. Выход\nПункт: ");
            var line = Console.ReadLine();
            if (line is null || line.Trim() == "0")
            {
                return;
            }
            if (!int.TryParse(line, out var item) || item < 1 || item > actions.Count)
            {
                Console.WriteLine("Введите номер из меню.");
                continue;
            }
            Execute(actions[item - 1]);
        }
    }

    private static void RunKeyboard(List<MenuAction> actions)
    {
        var open = false;
        var selected = 0;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("ЗАЯВКИ ИТ");
            Console.WriteLine(open ? "Главное меню ▴" : "Главное меню ▾ [Enter]");
            if (open)
            {
                Console.WriteLine("↑ ↓ выбрать   Enter открыть   Esc закрыть");
                for (var index = 0; index <= actions.Count; index++)
                {
                    var name = index == actions.Count ? "Выход" : actions[index].Name;
                    Console.WriteLine($" {(index == selected ? '›' : ' ')} {name}");
                }
            }
            else
            {
                Console.WriteLine("Esc — выход");
            }
            var key = Console.ReadKey(intercept: true).Key;
            switch (key)
            {
                case ConsoleKey.Escape when open:
                    open = false;
                    break;
                case ConsoleKey.Escape:
                    return;
                case ConsoleKey.UpArrow when open:
                    selected = (selected + actions.Count) % (actions.Count + 1);
                    break;
                case ConsoleKey.DownArrow when open:
                    selected = (selected + 1) % (actions.Count + 1);
                    break;
                case ConsoleKey.Enter when !open:
                    open = true;
                    break;
                case ConsoleKey.Enter when selected == actions.Count:
                    return;
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    Execute(actions[selected]);
                    Console.WriteLine("\nНажмите любую клавишу для возврата к меню.");
                    Console.ReadKey(intercept: true);
                    open = false;
                    break;
            }
        }
    }

    private static void Execute(MenuAction action)
    {
        try
        {
            action.Run();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Console.Error.WriteLine("Операция с реестром не завершилась. " + error.Message);
        }
    }
}
