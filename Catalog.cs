namespace ZayavkiIT;

internal sealed record Equipment(string Tag, string Room, string Description, bool Active);
internal sealed record Engineer(string Code, string Name);

internal static class Catalog
{
    public static IReadOnlyList<Equipment> Devices { get; } =
    [
        new("PC-101-01", "101", "Рабочая станция", true),
        new("PR-101-01", "101", "Принтер", true),
        new("PC-205-03", "205", "Рабочая станция", true),
        new("PC-205-04", "205", "Рабочая станция", false)
    ];

    public static IReadOnlyList<Engineer> Engineers { get; } =
    [
        new("E01", "Инженер А"),
        new("E02", "Инженер Б")
    ];

    public static IReadOnlyList<string> Categories { get; } =
        ["Питание", "Сеть", "Печать", "Другое"];
}
