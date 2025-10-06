using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Threading;
using BarcodeLaunch.Models;
using BarcodeLaunch.ViewModels;
using CommunityToolkit.Mvvm.Messaging;
using MsBox.Avalonia;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;

namespace BarcodeLaunch.Views;

public partial class MainView : UserControl {
    private readonly ObservableCollection<string> _logMessages = [];

    public MainView() {
        this.InitializeComponent();

        // This button does not belong to the ViewModel
        this.SwitchLanguageButton.Click += this.SwitchLanguageButton_Click;

        MainViewModel viewModel = new();
        this.DataContext = viewModel;

        // Bind the log collection to the ListBox
        this.LogListBox.ItemsSource = this._logMessages;
        // Cs_Txt_ApplicationStarted: Application started.
        this.AddLog(LocalizationResources.TextResources.Cs_Txt_ApplicationStarted);

        // Register message handler for opening URLs
        WeakReferenceMessenger.Default.Register<UrlMessage>(this, async (recipient, message) => await this.GeneralTryCatchGUI(() => {
            // Cs_Txt_InvalidUrl: Invalid URL: {0}
            if (!Uri.IsWellFormedUriString(message.Url, UriKind.Absolute)) {
                this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_InvalidUrl, message.Url));
                return Task.CompletedTask;
            }

            // Cs_Txt_OpeningUrl: Opening URL: {0}
            this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_OpeningUrl, message.Url));
            _ = Process.Start(new ProcessStartInfo(message.Url) { UseShellExecute = true });
            return Task.CompletedTask;
        }));

        // Register exception handler
        WeakReferenceMessenger.Default.Register<ErrorMessage>(this, async (recipient, ex) => await Dispatcher.UIThread.InvokeAsync(async () => {
            // Cs_Txt_ErrorWithMessage: Error: {0}
            this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_ErrorWithMessage, ex.Exception.Message));
            // Cs_Txt_Error: Error
            // Cs_Txt_ExceptionOccurred: An exception occurred:\n\n{0}
            _ = await MessageBoxManager.GetMessageBoxStandard(
                LocalizationResources.TextResources.Cs_Txt_Error,
                string.Format(LocalizationResources.TextResources.Cs_Txt_ExceptionOccurred, ex.Exception)
            ).ShowAsPopupAsync(this);
        }));

        // Register serial connection handlers
        WeakReferenceMessenger.Default.Register<SerialConnectedMessage>(this, (recipient, message) =>
            // Cs_Txt_ConnectedToPort: Connected to {0}. Baud rate: {1}.
            this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_ConnectedToPort, message.PortName, message.BaudRate)));

        WeakReferenceMessenger.Default.Register<SerialDisconnectedMessage>(this, (recipient, message) =>
            // Cs_Txt_DisconnectedFromPort: Disconnected from {0}.
            this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_DisconnectedFromPort, message.PortName)));

        // Register handler for refreshed ports
        WeakReferenceMessenger.Default.Register<PortsRefreshedMessage>(this, (recipient, message) =>
            // Cs_Txt_PortsRefreshed: Ports refreshed. Available: {0}. Selected: {1}.
            // Cs_Txt_NonePort: None
            this.AddLog(string.Format(
                LocalizationResources.TextResources.Cs_Txt_PortsRefreshed,
                string.Join(", ", message.Ports),
                message.SelectedPort ?? LocalizationResources.TextResources.Cs_Txt_NonePort
            )));
    }

    public void AddLog(string message) => Dispatcher.UIThread.Post(() => this._logMessages.Add($"[{DateTime.Now:HH:mm:ss}] {message}"));

    private async Task GeneralTryCatchGUI(Func<Task> action) {
        try {
            await action();
        }
        catch (Exception ex) {
            Debugger.Break();
            await Dispatcher.UIThread.InvokeAsync(async () => {
                // Cs_Txt_ErrorWithMessage: Error: {0}
                this.AddLog(string.Format(LocalizationResources.TextResources.Cs_Txt_ErrorWithMessage, ex.Message));
                // Cs_Txt_Error: Error
                // Cs_Txt_ExceptionOccurred: An exception occurred:\n\n{0}
                _ = await MessageBoxManager.GetMessageBoxStandard(
                    LocalizationResources.TextResources.Cs_Txt_Error,
                    string.Format(LocalizationResources.TextResources.Cs_Txt_ExceptionOccurred, ex)
                ).ShowAsPopupAsync(this);
            });
        }
    }

    private void SwitchLanguageButton_Click(object? sender, RoutedEventArgs e) {
        // TODO: support more than two languages
        if ((this.DataContext as MainViewModel)!.IsConnected) {
            throw new Exception("Cannot switch language while connected. 无法在连接时切换语言。");
        }

        bool isChinese = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName.Equals("zh", StringComparison.InvariantCultureIgnoreCase);
        if (isChinese) {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
        }
        else {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-Hans");
        }

        // Find the parent window and replace its content
        if (this.VisualRoot is Window window) {
            Debug.Assert(Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime, "Expected a classic desktop lifetime.");
            window.Content = new MainView();
        }
        else if (Avalonia.Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime singleViewLifetime) {
            singleViewLifetime.MainView = new MainView();
        }

        WeakReferenceMessenger.Default.UnregisterAll(this);
    }
}
