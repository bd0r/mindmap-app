using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using MindMapApp.Core.Services;
using MindMapApp.AI.Services;
using MindMapApp.ViewModels;
using MindMapApp.Views;

namespace MindMapApp;

public partial class App : Application
{
    private IHost? _host;
    
    public App()
    {
        this.InitializeComponent();
        ConfigureServices();
    }

    private void ConfigureServices()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Core services
                services.AddSingleton<IMindMapService, MindMapService>();
                services.AddSingleton<IFileService, FileService>();
                services.AddSingleton<IExportService, ExportService>();
                
                // AI services
                services.AddSingleton<IAIService, AIService>();
                services.AddSingleton<IEmbeddingService, EmbeddingService>();
                
                // ViewModels
                services.AddTransient<MainViewModel>();
                services.AddTransient<MindMapCanvasViewModel>();
                services.AddTransient<AIAssistantViewModel>();
                services.AddTransient<ExportViewModel>();
                
                // Views
                services.AddTransient<MainWindow>();
                services.AddTransient<MindMapCanvasView>();
                services.AddTransient<AIAssistantView>();
                services.AddTransient<ExportDialog>();
                
                // Logging
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });
            })
            .Build();
    }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        var mainWindow = _host?.Services.GetRequiredService<MainWindow>();
        mainWindow?.Activate();
    }

    public static T GetService<T>() where T : class
    {
        if ((App.Current as App)?._host?.Services.GetService(typeof(T)) is not T service)
        {
            throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
        }

        return service;
    }
}

