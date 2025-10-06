using BarcodeLaunch.Services.SerialPortServices;
using Microsoft.Extensions.Configuration;
using System.IO.Ports;

namespace BarcodeLaunch.Settings;

public class DefaultSettings {
    public string UrlPattern { get; }
    public int BaudRate { get; }
    public Parity Parity { get; }
    public int DataBits { get; }
    public StopBits StopBits { get; }
    public Handshake Handshake { get; }
    public SerialLineBreak LineBreak { get; }

    public DefaultSettings() {
        IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddIniFile("appsettings.ini", optional: true, reloadOnChange: true)
            .Build();

        this.UrlPattern = config.GetSection("AppSettings")["UrlPattern"] ?? "http://example.com/get/{0}";

        IConfigurationSection serialSection = config.GetSection("SerialSettings");
        this.BaudRate = int.TryParse(serialSection["BaudRate"], out int baud) ? baud : 115200;
        this.Parity = Enum.TryParse(serialSection["Parity"], out Parity parity) ? parity : Parity.None;
        this.DataBits = int.TryParse(serialSection["DataBits"], out int dataBits) ? dataBits : 8;
        this.StopBits = Enum.TryParse(serialSection["StopBits"], out StopBits stopBits) ? stopBits : StopBits.One;
        this.Handshake = Enum.TryParse(serialSection["Handshake"], out Handshake handshake) ? handshake : Handshake.None;
        this.LineBreak = Enum.TryParse(serialSection["LineBreak"], out SerialLineBreak lineBreak) ? lineBreak : SerialLineBreak.LF;
    }
}
