using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using BarcodeLaunch.Views;

namespace BarcodeLaunch;

public partial class App : Application {
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted() {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

        if (this.ApplicationLifetime is null) {
            // Do nothing. If you run the application in design mode (this uses the IDE previewer process), then ApplicationLifetime is null.
        }
        else if (this.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
            desktop.MainWindow = new MainWindow();
        }
        else if (this.ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform) {
            singleViewPlatform.MainView = new MainView();
        }
        else {
            throw new NotSupportedException("Unsupported application lifetime.");
        }

        base.OnFrameworkInitializationCompleted();
    }
}
