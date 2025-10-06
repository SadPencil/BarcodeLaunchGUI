using System.IO.Ports;

namespace BarcodeLaunch.Services.SerialPortServices;

public class SerialPortService : ISerialPortService {
    private SerialPort? _serialPort;

    public bool IsOpen => this._serialPort?.IsOpen ?? false;

    public void Open(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits, Handshake handshake, SerialLineBreak serialLineBreak) {
        this._serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits) {
            Handshake = handshake,
            NewLine = SerialLineBreakHelper.GetLineBreakString(serialLineBreak),
        };
        this._serialPort.DataReceived += (s, e) => {
            try {
                DataReceived?.Invoke(this, this._serialPort.ReadLine().Trim());
            }
            catch (Exception ex) {
                ErrorOccurred?.Invoke(this, ex);
            }
        };
        this._serialPort.Open();
    }

    public void Close() {
        if (this._serialPort != null && this._serialPort.IsOpen) {
            this._serialPort.Close();
            this._serialPort.Dispose();
            this._serialPort = null;
        }
    }

    public void Dispose() => this.Close();
    public IEnumerable<string> GetPortNames() => SerialPort.GetPortNames();

    public event EventHandler<string>? DataReceived;
    public event EventHandler<Exception>? ErrorOccurred;
}
