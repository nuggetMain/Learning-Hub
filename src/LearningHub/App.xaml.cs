using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using LearningHub.Services;

namespace LearningHub;

public partial class App : Application
{
    public static AppServices Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        AppLogger.Initialize();

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        try
        {
            AppLogger.LogInformation("Creating application services.");

            Services = new AppServices();

            AppLogger.LogInformation("Initializing database.");
            await Services.InitializeAsync();

            AppLogger.LogInformation("Database initialized successfully.");

            var window = new MainWindow();
            MainWindow = window;
            window.Show();

            AppLogger.LogInformation("Main window opened successfully.");
        }
        catch (Exception ex)
        {
            AppLogger.LogError("Application startup failed.", ex);

            MessageBox.Show(
                $"Не удалось запустить Learning Hub.\n\n{ex}\n\nЖурнал:\n{AppLogger.LogFilePath}",
                "Ошибка запуска",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(-1);
        }
    }

    private void OnDispatcherUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        AppLogger.LogError("WPF dispatcher exception.", e.Exception);

        MessageBox.Show(
            $"{e.Exception}\n\nЖурнал:\n{AppLogger.LogFilePath}",
            "Ошибка Learning Hub",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    private void OnUnhandledException(
        object sender,
        UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            AppLogger.LogError("Fatal exception.", ex);
        else
            AppLogger.LogError($"Fatal error: {e.ExceptionObject}");
    }

    private void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e)
    {
        AppLogger.LogError("Unobserved task exception.", e.Exception);
        e.SetObserved();
    }
}
