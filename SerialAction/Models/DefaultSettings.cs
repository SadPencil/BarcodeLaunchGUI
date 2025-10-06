using System.IO.Ports;

namespace SerialAction.Models;

public class DefaultSettings {
    public string UrlPattern { get; } = "http://example.com/get/{0}";
    public int BaudRate { get; } = 115200;
    public Parity Parity { get; } = Parity.None;
    public int DataBits { get; } = 8;
    public StopBits StopBits { get; } = StopBits.One;
    public Handshake Handshake { get; } = Handshake.None;
}
