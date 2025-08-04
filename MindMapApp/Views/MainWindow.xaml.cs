using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MindMapApp.ViewModels;

namespace MindMapApp.Views;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; }

    public MainWindow()
    {
        this.InitializeComponent();
        ViewModel = App.GetService<MainViewModel>();
        this.DataContext = ViewModel;
        
        // Set window properties
        this.Title = "MindMapApp - AI-Powered Mind Mapping";
        this.SetTitleBar(null); // Use custom title bar
        
        // Initialize window size
        this.AppWindow.Resize(new Windows.Graphics.SizeInt32(1400, 900));
        
        // Center the window
        var displayArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(this.AppWindow.Id, Microsoft.UI.Windowing.DisplayAreaFallback.Nearest);
        if (displayArea != null)
        {
            var centerX = (displayArea.WorkArea.Width - 1400) / 2;
            var centerY = (displayArea.WorkArea.Height - 900) / 2;
            this.AppWindow.Move(new Windows.Graphics.PointInt32(centerX, centerY));
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.AppWindow.SetPresenter(Microsoft.UI.Windowing.AppWindowPresenterKind.Overlapped);
        ((Microsoft.UI.Windowing.OverlappedPresenter)this.AppWindow.Presenter).Minimize();
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        var presenter = this.AppWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter;
        if (presenter != null)
        {
            if (presenter.State == Microsoft.UI.Windowing.OverlappedPresenterState.Maximized)
            {
                presenter.Restore();
                MaximizeButton.Content = "\uE922"; // Maximize icon
            }
            else
            {
                presenter.Maximize();
                MaximizeButton.Content = "\uE923"; // Restore icon
            }
        }
    }

    private async void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        // Check for unsaved changes
        if (ViewModel.CurrentMindMap.HasUnsavedChanges)
        {
            var dialog = new ContentDialog
            {
                Title = "Unsaved Changes",
                Content = "You have unsaved changes. Do you want to save before closing?",
                PrimaryButtonText = "Save",
                SecondaryButtonText = "Don't Save",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            
            switch (result)
            {
                case ContentDialogResult.Primary:
                    await ViewModel.SaveMindMapCommand.ExecuteAsync(null);
                    break;
                case ContentDialogResult.Secondary:
                    break;
                case ContentDialogResult.None:
                    return; // Cancel close
            }
        }
        
        this.Close();
    }

    private void Window_Closed(object sender, WindowEventArgs args)
    {
        // Cleanup resources
        ViewModel?.Dispose();
    }
}

