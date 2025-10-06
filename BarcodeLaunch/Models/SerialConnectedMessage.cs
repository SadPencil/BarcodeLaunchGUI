namespace BarcodeLaunch.Models;
public class SerialConnectedMessage {
    public required string PortName { get; init; }
    public required int BaudRate { get; init; }

    public SerialConnectedMessage() { }
}
