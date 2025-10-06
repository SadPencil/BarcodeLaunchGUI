using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Messaging;
using MsBox.Avalonia;
using SerialAction.Models;
using SerialAction.ViewModels;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace SerialAction.Views;

public partial class MainView : UserControl {
    private readonly ObservableCollection<string> _logMessages = [];

    public MainView() {
        this.InitializeComponent();

        MainViewModel viewModel = new();
        this.DataContext = viewModel;

        // Bind the log collection to the ListBox
        this.LogListBox.ItemsSource = this._logMessages;
        this.AddLog("Application started.");

        // Register message handler for opening URLs
        WeakReferenceMessenger.Default.Register<UrlMessage>(this, async (recipient, message) => await this.GeneralTryCatchGUI(() => {
            // Validate URL
            if (!Uri.IsWellFormedUriString(message.Url, UriKind.Absolute)) {
                this.AddLog($"Invalid URL: {message.Url}");
                return Task.CompletedTask;
            }

            this.AddLog($"Opening URL: {message.Url}");
            _ = Process.Start(new ProcessStartInfo(message.Url) { UseShellExecute = true });
            return Task.CompletedTask;
        }));

        // Register exception handler
        WeakReferenceMessenger.Default.Register<ErrorMessage>(this, async (recipient, ex) => await Dispatcher.UIThread.InvokeAsync(async () => {
            this.AddLog($"Error: {ex.Exception.Message}");
            _ = await MessageBoxManager.GetMessageBoxStandard("Error", $"An exception occurred:\n\n{ex.Exception}").ShowAsPopupAsync(this);
        }));

        // Register serial connection handlers
        WeakReferenceMessenger.Default.Register<SerialConnectedMessage>(this, (recipient, message) =>
            this.AddLog($"Connected to {message.PortName}. Baud rate: {message.BaudRate}."));

        WeakReferenceMessenger.Default.Register<SerialDisconnectedMessage>(this, (recipient, message) =>
            this.AddLog($"Disconnected from {message.PortName}."));

        // Register handler for refreshed ports
        WeakReferenceMessenger.Default.Register<PortsRefreshedMessage>(this, (recipient, message) => this.AddLog($"Ports refreshed. Available: {string.Join(", ", message.Ports)}. Selected: {message.SelectedPort ?? "None"}"));
    }

    public void AddLog(string message) => Dispatcher.UIThread.Post(() => this._logMessages.Add($"[{DateTime.Now:HH:mm:ss}] {message}"));

    private async Task GeneralTryCatchGUI(Func<Task> action) {
        try {
            await action();
        }
        catch (Exception ex) {
            Debugger.Break();
            await Dispatcher.UIThread.InvokeAsync(async () => {
                this.AddLog($"Error: {ex.Message}");
                _ = await MessageBoxManager.GetMessageBoxStandard("Error", $"An exception occurred:\n\n{ex}").ShowAsPopupAsync(this);
            });
        }
    }
}
