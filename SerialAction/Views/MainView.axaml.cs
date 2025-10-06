using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Messaging;
using MsBox.Avalonia;
using SerialAction.Models;
using SerialAction.ViewModels;
using System.Diagnostics;

namespace SerialAction.Views;

public partial class MainView : UserControl {
    public MainView() {
        this.InitializeComponent();

        MainViewModel viewModel = new();
        this.DataContext = viewModel;

        // Register message handler for opening URLs
        WeakReferenceMessenger.Default.Register<UrlMessage>(this, async (recipient, message) => {
            try {
                _ = Process.Start(new ProcessStartInfo(message.Url) { UseShellExecute = true });

            }
            catch (Exception ex) {
                await Dispatcher.UIThread.Invoke(async () => {
                    _ = await MessageBoxManager.GetMessageBoxStandard("Fatal Error", $"An unhandled exception occurred:\n\n{ex}").ShowAsPopupAsync(this);
                });
            }
        });

        // Register exception handler
        WeakReferenceMessenger.Default.Register<ErrorMessage>(this, async (recipient, ex) => await Dispatcher.UIThread.Invoke(async () => {
            _ = await MessageBoxManager.GetMessageBoxStandard("Error", $"An exception occurred:\n\n{ex.Exception}").ShowAsPopupAsync(this);
        }));
    }
}
