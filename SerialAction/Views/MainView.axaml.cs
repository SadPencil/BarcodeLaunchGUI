using Avalonia.Controls;
using CommunityToolkit.Mvvm.Messaging;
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
        WeakReferenceMessenger.Default.Register<UrlMessage>(this, (recipient, message) =>
            // TODO: handle exceptions
            _ = Process.Start(new ProcessStartInfo(message.Value) { UseShellExecute = true }));
    }
}
