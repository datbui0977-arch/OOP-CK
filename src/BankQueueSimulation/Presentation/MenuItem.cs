namespace BankQueueSimulation.Presentation;

/// <summary>Một dòng trong menu: phím chọn, nhãn, hành động.</summary>
public sealed class MenuItem
{
    public MenuItem(string key, string label, Action action)
    {
        Key = key;
        Label = label;
        Action = action ?? throw new ArgumentNullException(nameof(action));
    }

    public string Key { get; }

    public string Label { get; }

    public Action Action { get; }
}
