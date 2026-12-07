using System.Text;
using System.Text.Json;
using ZayavkiIT;

Console.InputEncoding = new UTF8Encoding(false);
Console.OutputEncoding = new UTF8Encoding(false);

if (args.Length > 1 || args.Contains("--help"))
{
    Console.WriteLine("Заявки ИТ. Аргумент — путь к JSON-файлу реестра.");
    return args.Length > 1 ? 2 : 0;
}

try
{
    var file = args.Length == 1 ? args[0] : Path.Combine("data", "tickets.json");
    TicketConsole.Run(new TicketStore(file));
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or JsonException)
{
    Console.Error.WriteLine("Ошибка открытия реестра. " + error.Message);
    return 1;
}
