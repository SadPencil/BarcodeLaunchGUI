using System.IO.Ports;

namespace SerialAction.Services;

public interface ISerialPortService : IDisposable {
    public bool IsOpen { get; }
    public void Open(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits, Handshake handshake);
    public void Close();
    public IEnumerable<string> GetPortNames();
    public event EventHandler<string> DataReceived;
}
