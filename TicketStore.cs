using System.Text.Json;

namespace ZayavkiIT;

internal sealed record TicketEvent(DateTimeOffset When, string? PriorEngineer, string NewEngineer, string Reason);
internal sealed record Ticket(
    int Id,
    string Room,
    string EquipmentTag,
    string Category,
    string Description,
    DateTimeOffset CreatedUtc,
    string? AssignedEngineer,
    int Version,
    List<TicketEvent> History)
{
    public string Status => AssignedEngineer is null ? "Новая" : "Назначена";
    public string Number => $"IT-{Id:0000}";
}

internal sealed class TicketStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
    };

    private readonly string path;

    public TicketStore(string filename)
    {
        path = Path.GetFullPath(filename);
    }

    public List<Ticket> List()
    {
        using var access = Lock();
        return Read();
    }

    public Ticket Add(Equipment equipment, string category, string description)
    {
        using var access = Lock();
        var tickets = Read();
        var nextId = tickets.Count == 0 ? 1 : checked(tickets.Max(t => t.Id) + 1);
        var ticket = new Ticket(nextId, equipment.Room, equipment.Tag, category, description,
                                DateTimeOffset.UtcNow, null, 1, []);
        tickets.Add(ticket);
        Write(tickets);
        return ticket;
    }

    public Ticket? Assign(int id, int expectedVersion, string engineer, string reason)
    {
        using var access = Lock();
        var tickets = Read();
        var index = tickets.FindIndex(t => t.Id == id && t.Version == expectedVersion);
        if (index < 0)
        {
            return null;
        }
        var previous = tickets[index];
        var history = new List<TicketEvent>(previous.History)
        {
            new(DateTimeOffset.UtcNow, previous.AssignedEngineer, engineer, reason)
        };
        var updated = previous with
        {
            AssignedEngineer = engineer,
            Version = checked(previous.Version + 1),
            History = history
        };
        tickets[index] = updated;
        Write(tickets);
        return updated;
    }

    private FileStream Lock()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        return new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    private List<Ticket> Read()
    {
        if (!File.Exists(path))
        {
            return [];
        }
        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<List<Ticket>>(stream, JsonOptions)
            ?? throw new JsonException("В файле отсутствует список заявок.");
    }

    private void Write(List<Ticket> tickets)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, tickets, JsonOptions);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
