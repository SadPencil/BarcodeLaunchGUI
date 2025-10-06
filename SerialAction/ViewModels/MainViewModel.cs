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
    private string? _selectedPort;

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

        this._serialPortService.DataReceived += this.OnDataReceived;

        this._refreshPorts();
    }

    private void _refreshPorts() {
        if (this.IsConnected) {
            throw new InvalidOperationException("Cannot refresh ports while connected.");
        }

        string? selectedPort = this.SelectedPort;

        List<string> availablePorts = this._serialPortService.GetPortNames().ToList();

        this.AvailablePorts.Clear();
        foreach (string? port in availablePorts) {
            this.AvailablePorts.Add(port);
        }

        if (selectedPort is not null && availablePorts.Contains(selectedPort)) {
            this.SelectedPort = selectedPort;
        }
        else {
            this.SelectedPort = this.AvailablePorts.FirstOrDefault();
        }
    }

    [RelayCommand(CanExecute = nameof(CanRefreshPorts))]

    private void RefreshPorts() => this._refreshPorts();

    private bool CanRefreshPorts() => !this.IsConnected;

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

    partial void OnSelectedPortChanged(string? value) {
        // A workaround to refresh the command states. 
        // Ideally, I think the MVVM toolkit should handle this automatically.
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
        RefreshPortsCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsConnectedChanged(bool value) {
        // A workaround to refresh the command states. 
        // Ideally, I think the MVVM toolkit should handle this automatically.
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
        RefreshPortsCommand.NotifyCanExecuteChanged();
    }

    private void OnDataReceived(object sender, string data) {
        if (!string.IsNullOrEmpty(data)) {
            string url = string.Format(this.UrlPattern, data);
            _ = this._messenger.Send(new UrlMessage(url));
        }
    }

}
