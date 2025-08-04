using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace MindMapApp.Core.Models;

public class MindMap : INotifyPropertyChanged
{
    private string _id = Guid.NewGuid().ToString();
    private string _title = "New Mind Map";
    private string _description = string.Empty;
    private ObservableCollection<MindMapNode> _nodes = new();
    private ObservableCollection<MindMapConnection> _connections = new();
    private string? _rootNodeId;
    private double _canvasWidth = 2000;
    private double _canvasHeight = 2000;
    private double _zoomLevel = 1.0;
    private double _panX = 0;
    private double _panY = 0;
    private string _backgroundColor = "#FFFFFF";
    private bool _showGrid = true;
    private double _gridSize = 20;
    private string _filePath = string.Empty;
    private bool _hasUnsavedChanges;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _modifiedAt = DateTime.UtcNow;
    private string _version = "1.0";

    [JsonPropertyName("id")]
    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [JsonPropertyName("title")]
    public string Title
    {
        get => _title;
        set
        {
            if (SetProperty(ref _title, value))
            {
                HasUnsavedChanges = true;
                ModifiedAt = DateTime.UtcNow;
            }
        }
    }

    [JsonPropertyName("description")]
    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value))
            {
                HasUnsavedChanges = true;
                ModifiedAt = DateTime.UtcNow;
            }
        }
    }

    [JsonPropertyName("nodes")]
    public ObservableCollection<MindMapNode> Nodes
    {
        get => _nodes;
        set => SetProperty(ref _nodes, value);
    }

    [JsonPropertyName("connections")]
    public ObservableCollection<MindMapConnection> Connections
    {
        get => _connections;
        set => SetProperty(ref _connections, value);
    }

    [JsonPropertyName("rootNodeId")]
    public string? RootNodeId
    {
        get => _rootNodeId;
        set => SetProperty(ref _rootNodeId, value);
    }

    [JsonPropertyName("canvasWidth")]
    public double CanvasWidth
    {
        get => _canvasWidth;
        set => SetProperty(ref _canvasWidth, value);
    }

    [JsonPropertyName("canvasHeight")]
    public double CanvasHeight
    {
        get => _canvasHeight;
        set => SetProperty(ref _canvasHeight, value);
    }

    [JsonPropertyName("zoomLevel")]
    public double ZoomLevel
    {
        get => _zoomLevel;
        set => SetProperty(ref _zoomLevel, Math.Max(0.1, Math.Min(5.0, value)));
    }

    [JsonPropertyName("panX")]
    public double PanX
    {
        get => _panX;
        set => SetProperty(ref _panX, value);
    }

    [JsonPropertyName("panY")]
    public double PanY
    {
        get => _panY;
        set => SetProperty(ref _panY, value);
    }

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor
    {
        get => _backgroundColor;
        set => SetProperty(ref _backgroundColor, value);
    }

    [JsonPropertyName("showGrid")]
    public bool ShowGrid
    {
        get => _showGrid;
        set => SetProperty(ref _showGrid, value);
    }

    [JsonPropertyName("gridSize")]
    public double GridSize
    {
        get => _gridSize;
        set => SetProperty(ref _gridSize, value);
    }

    [JsonIgnore]
    public string FilePath
    {
        get => _filePath;
        set => SetProperty(ref _filePath, value);
    }

    [JsonIgnore]
    public bool HasUnsavedChanges
    {
        get => _hasUnsavedChanges;
        set => SetProperty(ref _hasUnsavedChanges, value);
    }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
    }

    [JsonPropertyName("modifiedAt")]
    public DateTime ModifiedAt
    {
        get => _modifiedAt;
        set => SetProperty(ref _modifiedAt, value);
    }

    [JsonPropertyName("version")]
    public string Version
    {
        get => _version;
        set => SetProperty(ref _version, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MindMap()
    {
        Nodes.CollectionChanged += (s, e) => 
        {
            HasUnsavedChanges = true;
            ModifiedAt = DateTime.UtcNow;
        };
        
        Connections.CollectionChanged += (s, e) => 
        {
            HasUnsavedChanges = true;
            ModifiedAt = DateTime.UtcNow;
        };
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    public MindMapNode? GetNodeById(string id)
    {
        return Nodes.FirstOrDefault(n => n.Id == id);
    }

    public MindMapConnection? GetConnectionById(string id)
    {
        return Connections.FirstOrDefault(c => c.Id == id);
    }

    public void AddNode(MindMapNode node)
    {
        Nodes.Add(node);
        if (RootNodeId == null)
        {
            RootNodeId = node.Id;
        }
    }

    public void RemoveNode(string nodeId)
    {
        var node = GetNodeById(nodeId);
        if (node == null) return;

        // Remove all connections involving this node
        var connectionsToRemove = Connections
            .Where(c => c.SourceNodeId == nodeId || c.TargetNodeId == nodeId)
            .ToList();

        foreach (var connection in connectionsToRemove)
        {
            Connections.Remove(connection);
        }

        // Update parent-child relationships
        if (node.ParentNodeId != null)
        {
            var parent = GetNodeById(node.ParentNodeId);
            parent?.RemoveChild(nodeId);
        }

        foreach (var childId in node.ChildNodeIds.ToList())
        {
            var child = GetNodeById(childId);
            if (child != null)
            {
                child.ParentNodeId = null;
            }
        }

        // Update root node if necessary
        if (RootNodeId == nodeId)
        {
            RootNodeId = Nodes.FirstOrDefault(n => n.Id != nodeId)?.Id;
        }

        Nodes.Remove(node);
    }

    public void AddConnection(MindMapConnection connection)
    {
        // Ensure nodes exist
        var sourceNode = GetNodeById(connection.SourceNodeId);
        var targetNode = GetNodeById(connection.TargetNodeId);
        
        if (sourceNode == null || targetNode == null) return;

        // Update parent-child relationship
        sourceNode.AddChild(connection.TargetNodeId);
        targetNode.ParentNodeId = connection.SourceNodeId;

        Connections.Add(connection);
    }

    public void RemoveConnection(string connectionId)
    {
        var connection = GetConnectionById(connectionId);
        if (connection == null) return;

        // Update parent-child relationship
        var sourceNode = GetNodeById(connection.SourceNodeId);
        var targetNode = GetNodeById(connection.TargetNodeId);
        
        sourceNode?.RemoveChild(connection.TargetNodeId);
        if (targetNode != null)
        {
            targetNode.ParentNodeId = null;
        }

        Connections.Remove(connection);
    }

    public void ClearSelection()
    {
        foreach (var node in Nodes)
        {
            node.IsSelected = false;
        }
        
        foreach (var connection in Connections)
        {
            connection.IsSelected = false;
        }
    }

    public List<MindMapNode> GetSelectedNodes()
    {
        return Nodes.Where(n => n.IsSelected).ToList();
    }

    public List<MindMapConnection> GetSelectedConnections()
    {
        return Connections.Where(c => c.IsSelected).ToList();
    }
}

