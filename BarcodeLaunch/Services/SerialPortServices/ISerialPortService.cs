using System.IO.Ports;

namespace BarcodeLaunch.Services.SerialPortServices;

public interface ISerialPortService : IDisposable {
    public bool IsOpen { get; }
    public void Open(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits, Handshake handshake, SerialLineBreak serialLineBreak);
    public void Close();
    public IEnumerable<string> GetPortNames();
    public event EventHandler<string> DataReceived;
    public event EventHandler<Exception> ErrorOccurred;
}
