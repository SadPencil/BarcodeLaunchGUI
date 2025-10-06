using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SerialAction.Models;
using SerialAction.Services;
using System.Collections.ObjectModel;
using System.IO.Ports;

namespace SerialAction.ViewModels;

public partial class MainViewModel : ViewModelBase {
    private readonly ISerialPortService _serialPortService;
    private readonly IMessenger _messenger;

    [ObservableProperty]
    private string _urlPattern;

    public ObservableCollection<string> AvailablePorts { get; } = [];

    [ObservableProperty]
    private string _selectedPort;

    [ObservableProperty]
    private int _baudRate;

    [ObservableProperty]
    private Parity _parity;

    [ObservableProperty]
    private int _dataBits = 8;

    [ObservableProperty]
    private StopBits _stopBits;

    [ObservableProperty]
    private Handshake _handshake;

    [ObservableProperty]
    private bool _isConnected;

    public MainViewModel() : this(new SerialPortService(), WeakReferenceMessenger.Default, new DefaultSettings()) {
    }

    public MainViewModel(ISerialPortService serialPortService, IMessenger messenger, DefaultSettings settings) {
        this._serialPortService = serialPortService;
        this._messenger = messenger;

        // Initialize properties with default settings
        this.UrlPattern = settings.UrlPattern;
        this.BaudRate = settings.BaudRate;
        this.Parity = settings.Parity;
        this.DataBits = settings.DataBits;
        this.StopBits = settings.StopBits;
        this.Handshake = settings.Handshake;

        // TODO: Refresh port list periodically or on demand
        foreach (string? port in this._serialPortService.GetPortNames()) {
            this.AvailablePorts.Add(port);
        }

        if (this.AvailablePorts.Count > 0) {
            this.SelectedPort = this.AvailablePorts[0];
        }

        this._serialPortService.DataReceived += this.OnDataReceived;
    }

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private void Connect() {
        this._serialPortService.Open(this.SelectedPort, this.BaudRate, this.Parity, this.DataBits, this.StopBits, this.Handshake);
        this.IsConnected = true;
    }

    private bool CanConnect() => !this.IsConnected && !string.IsNullOrEmpty(this.SelectedPort);

    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private void Disconnect() {
        this._serialPortService.Close();
        this.IsConnected = false;
    }

    private bool CanDisconnect() => this.IsConnected;

    partial void OnIsConnectedChanged(bool value) {
        // A workaround to refresh the command states. 
        // Ideally, I think the MVVM toolkit should handle this automatically.
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
    }

    private void OnDataReceived(object sender, string data) {
        if (!string.IsNullOrEmpty(data)) {
            string url = string.Format(this.UrlPattern, data);
            _ = this._messenger.Send(new UrlMessage(url));
        }
    }

}
