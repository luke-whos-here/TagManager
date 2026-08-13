using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using TagManager.Services;
using TagManager.ViewModels;
using TagManager.Views;

namespace TagManager;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Minimal composition root. Swap in a DI container later if it grows.
            var window = new MainWindow();
            var datasetService = new DatasetService();
            var folderPicker = new FolderPicker(window);   // needs the TopLevel for StorageProvider

            window.DataContext = new MainWindowViewModel(datasetService, folderPicker);
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}