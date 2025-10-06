namespace BarcodeLaunch.Models;

public class PortsRefreshedMessage {
    public required IReadOnlyList<string> Ports { get; init; }
    public string? SelectedPort { get; init; }

    public PortsRefreshedMessage() { }
}
