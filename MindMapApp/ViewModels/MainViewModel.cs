using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Media;
using MindMapApp.Core.Models;
using MindMapApp.Core.Services;
using System.Collections.ObjectModel;

namespace MindMapApp.ViewModels;

public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly IMindMapService _mindMapService;
    private readonly IFileService _fileService;
    private readonly IExportService _exportService;

    [ObservableProperty]
    private MindMap _currentMindMap;

    [ObservableProperty]
    private MindMapCanvasViewModel _canvasViewModel;

    [ObservableProperty]
    private AIAssistantViewModel _aIAssistantViewModel;

    [ObservableProperty]
    private bool _isSelectToolActive = true;

    [ObservableProperty]
    private bool _isNodeToolActive;

    [ObservableProperty]
    private bool _isConnectionToolActive;

    [ObservableProperty]
    private bool _isAIAssistantVisible;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private string _selectedFontFamily = "Segoe UI";

    [ObservableProperty]
    private int _selectedFontSize = 14;

    [ObservableProperty]
    private bool _isBoldSelected;

    [ObservableProperty]
    private bool _isItalicSelected;

    [ObservableProperty]
    private bool _isUnderlineSelected;

    [ObservableProperty]
    private SolidColorBrush _selectedColor = new(Microsoft.UI.Colors.Blue);

    public ObservableCollection<string> FontFamilies { get; }
    public ObservableCollection<int> FontSizes { get; }

    public string ZoomPercentage => $"{(CurrentMindMap.ZoomLevel * 100):F0}%";
    public string NodeCountStatus => $"Nodes: {CurrentMindMap.Nodes.Count}";
    public string ZoomStatus => $"Zoom: {ZoomPercentage}";

    public MainViewModel(
        IMindMapService mindMapService,
        IFileService fileService,
        IExportService exportService,
        MindMapCanvasViewModel canvasViewModel,
        AIAssistantViewModel aiAssistantViewModel)
    {
        _mindMapService = mindMapService;
        _fileService = fileService;
        _exportService = exportService;
        _canvasViewModel = canvasViewModel;
        _aIAssistantViewModel = aiAssistantViewModel;

        // Initialize with new mind map
        _currentMindMap = new MindMap();
        
        // Initialize font collections
        FontFamilies = new ObservableCollection<string>
        {
            "Segoe UI", "Arial", "Calibri", "Times New Roman", "Verdana", "Tahoma", "Georgia"
        };
        
        FontSizes = new ObservableCollection<int>
        {
            8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72
        };

        // Subscribe to property changes
        CurrentMindMap.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MindMap.ZoomLevel))
            {
                OnPropertyChanged(nameof(ZoomPercentage));
                OnPropertyChanged(nameof(ZoomStatus));
            }
            else if (e.PropertyName == nameof(MindMap.HasUnsavedChanges))
            {
                UpdateStatusMessage();
            }
        };

        CurrentMindMap.Nodes.CollectionChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(NodeCountStatus));
        };

        // Initialize canvas with current mind map
        CanvasViewModel.Initialize(CurrentMindMap);
        
        // Initialize AI assistant
        AIAssistantViewModel.Initialize(this);
    }

    [RelayCommand]
    private async Task NewMindMapAsync()
    {
        if (CurrentMindMap.HasUnsavedChanges)
        {
            // TODO: Show save dialog
        }

        CurrentMindMap = new MindMap();
        CanvasViewModel.Initialize(CurrentMindMap);
        StatusMessage = "New mind map created";
    }

    [RelayCommand]
    private async Task OpenMindMapAsync()
    {
        try
        {
            var mindMap = await _fileService.OpenMindMapAsync();
            if (mindMap != null)
            {
                CurrentMindMap = mindMap;
                CanvasViewModel.Initialize(CurrentMindMap);
                StatusMessage = $"Opened: {CurrentMindMap.Title}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening file: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task SaveMindMapAsync()
    {
        try
        {
            await _fileService.SaveMindMapAsync(CurrentMindMap);
            CurrentMindMap.HasUnsavedChanges = false;
            StatusMessage = $"Saved: {CurrentMindMap.Title}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving file: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ShowExportDialogAsync()
    {
        // TODO: Implement export dialog
        StatusMessage = "Export functionality coming soon";
    }

    [RelayCommand]
    private void ToggleAIAssistant()
    {
        IsAIAssistantVisible = !IsAIAssistantVisible;
        StatusMessage = IsAIAssistantVisible ? "AI Assistant opened" : "AI Assistant closed";
    }

    [RelayCommand]
    private async Task ShowSettingsAsync()
    {
        // TODO: Implement settings dialog
        StatusMessage = "Settings dialog coming soon";
    }

    partial void OnIsSelectToolActiveChanged(bool value)
    {
        if (value)
        {
            IsNodeToolActive = false;
            IsConnectionToolActive = false;
            CanvasViewModel.SetTool(CanvasTool.Select);
        }
    }

    partial void OnIsNodeToolActiveChanged(bool value)
    {
        if (value)
        {
            IsSelectToolActive = false;
            IsConnectionToolActive = false;
            CanvasViewModel.SetTool(CanvasTool.AddNode);
        }
    }

    partial void OnIsConnectionToolActiveChanged(bool value)
    {
        if (value)
        {
            IsSelectToolActive = false;
            IsNodeToolActive = false;
            CanvasViewModel.SetTool(CanvasTool.AddConnection);
        }
    }

    partial void OnSelectedFontFamilyChanged(string value)
    {
        ApplyFormattingToSelectedNodes();
    }

    partial void OnSelectedFontSizeChanged(int value)
    {
        ApplyFormattingToSelectedNodes();
    }

    partial void OnIsBoldSelectedChanged(bool value)
    {
        ApplyFormattingToSelectedNodes();
    }

    partial void OnIsItalicSelectedChanged(bool value)
    {
        ApplyFormattingToSelectedNodes();
    }

    partial void OnIsUnderlineSelectedChanged(bool value)
    {
        ApplyFormattingToSelectedNodes();
    }

    private void ApplyFormattingToSelectedNodes()
    {
        var selectedNodes = CurrentMindMap.GetSelectedNodes();
        foreach (var node in selectedNodes)
        {
            node.FontFamily = SelectedFontFamily;
            node.FontSize = SelectedFontSize;
            // TODO: Apply bold, italic, underline formatting
        }
        
        if (selectedNodes.Any())
        {
            StatusMessage = $"Formatting applied to {selectedNodes.Count} node(s)";
        }
    }

    private void UpdateStatusMessage()
    {
        if (CurrentMindMap.HasUnsavedChanges)
        {
            StatusMessage = "Mind map has unsaved changes";
        }
        else
        {
            StatusMessage = "Ready";
        }
    }

    public void Dispose()
    {
        CanvasViewModel?.Dispose();
        AIAssistantViewModel?.Dispose();
    }
}

public enum CanvasTool
{
    Select,
    AddNode,
    AddConnection
}

