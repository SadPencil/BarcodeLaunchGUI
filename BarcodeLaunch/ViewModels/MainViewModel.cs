using BarcodeLaunch.Models;
using BarcodeLaunch.Services.SerialPortServices;
using BarcodeLaunch.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO.Ports;

namespace BarcodeLaunch.ViewModels;

public partial class MainViewModel : ViewModelBase {
    private readonly ISerialPortService _serialPortService;

    public string Version { get; } = GitVersionInformation.AssemblySemVer;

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
    private SerialLineBreak _serialLineBreak;

    [ObservableProperty]
    private bool _isConnected;

    public ObservableCollection<int> BaudRatePresets { get; } = [110, 300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 56000, 57600, 115200, 128000, 230400, 256000, 460800, 921600];

    public MainViewModel() : this(new SerialPortService(), new DefaultSettings()) {
    }

    public MainViewModel(ISerialPortService serialPortService, DefaultSettings settings) {
        this._serialPortService = serialPortService;

        // Initialize properties with default settings
        this.UrlPattern = settings.UrlPattern;
        this.BaudRate = settings.BaudRate;
        this.Parity = settings.Parity;
        this.DataBits = settings.DataBits;
        this.StopBits = settings.StopBits;
        this.Handshake = settings.Handshake;
        this.SerialLineBreak = settings.LineBreak;

        this._serialPortService.DataReceived += this.OnSerialDataReceived;
        this._serialPortService.ErrorOccurred += this.OnSerialErrorOccurred;

        this._refreshPorts();
    }

    private void OnSerialErrorOccurred(object? sender, Exception e) => this.GeneralTryCatchGUI(() => {
        Debugger.Break();
        _ = WeakReferenceMessenger.Default.Send(new ErrorMessage() { Exception = e });
    });

    ~MainViewModel() {
        this._serialPortService.DataReceived -= this.OnSerialDataReceived;
        this._serialPortService.ErrorOccurred -= this.OnSerialErrorOccurred;
        this._serialPortService.Close();
    }

    private void _refreshPorts() {
        if (this.IsConnected) {
            // Cs_Txt_CannotRefreshPortsWhileConnected: Cannot refresh ports while connected.
            throw new InvalidOperationException(LocalizationResources.TextResources.Cs_Txt_CannotRefreshPortsWhileConnected);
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

    private void RefreshPorts() => this.GeneralTryCatchGUI(() => {
        this._refreshPorts();
        _ = WeakReferenceMessenger.Default.Send(new PortsRefreshedMessage {
            Ports = this.AvailablePorts.ToList(),
            SelectedPort = this.SelectedPort
        });
    });

    private bool CanRefreshPorts() => !this.IsConnected;

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private void Connect() => this.GeneralTryCatchGUI(() => {
        if (this.SelectedPort is null) {
            // Cs_Txt_NoPortSelected: No port selected.
            throw new InvalidOperationException(LocalizationResources.TextResources.Cs_Txt_NoPortSelected);
        }

        this._serialPortService.Open(this.SelectedPort, this.BaudRate, this.Parity, this.DataBits, this.StopBits, this.Handshake, this.SerialLineBreak);
        this.IsConnected = true;

        _ = WeakReferenceMessenger.Default.Send(new SerialConnectedMessage() { PortName = this.SelectedPort, BaudRate = this.BaudRate });
    });

    private bool CanConnect() => !this.IsConnected && !string.IsNullOrEmpty(this.SelectedPort);

    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private void Disconnect() => this.GeneralTryCatchGUI(() => {
        this._serialPortService.Close();
        this.IsConnected = false;
        _ = WeakReferenceMessenger.Default.Send(new SerialDisconnectedMessage() { PortName = this.SelectedPort });
    });

    private bool CanDisconnect() => this.IsConnected;

    partial void OnSelectedPortChanged(string? value) {
        // A workaround to refresh the command states. 
        // Ideally, I think the MVVM toolkit should handle this automatically.
        // Maybe I need to consider switching to ReactiveUI since I have to write this kind of boilerplate code anyway.
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
        RefreshPortsCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsConnectedChanged(bool value) {
        // A workaround to refresh the command states. 
        // Ideally, I think the MVVM toolkit should handle this automatically.
        // Maybe I need to consider switching to ReactiveUI since I have to write this kind of boilerplate code anyway.
        ConnectCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
        RefreshPortsCommand.NotifyCanExecuteChanged();
    }

    private void OnSerialDataReceived(object? sender, string data) => this.GeneralTryCatchGUI(() => {
        if (!string.IsNullOrEmpty(data)) {
            string url = string.Format(this.UrlPattern, data);
            _ = WeakReferenceMessenger.Default.Send(new UrlMessage() { Url = url });
        }
    });

    private void GeneralTryCatchGUI(Action action) {
        try {
            action();
        }
        catch (Exception ex) {
            Debugger.Break();
            _ = WeakReferenceMessenger.Default.Send(new ErrorMessage() { Exception = ex });
        }
    }

    private async Task GeneralTryCatchGUI(Func<Task> action) {
        try {
            await action();
        }
        catch (Exception ex) {
            Debugger.Break();
            _ = WeakReferenceMessenger.Default.Send(new ErrorMessage() { Exception = ex });
        }
    }
}
