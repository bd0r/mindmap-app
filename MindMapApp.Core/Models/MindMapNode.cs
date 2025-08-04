using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace MindMapApp.Core.Models;

public class MindMapNode : INotifyPropertyChanged
{
    private string _id = Guid.NewGuid().ToString();
    private string _text = string.Empty;
    private double _x;
    private double _y;
    private double _width = 120;
    private double _height = 60;
    private string _backgroundColor = "#0078D4";
    private string _textColor = "#FFFFFF";
    private string _borderColor = "#005A9E";
    private double _borderThickness = 2;
    private double _cornerRadius = 8;
    private int _fontSize = 14;
    private string _fontFamily = "Segoe UI";
    private bool _isSelected;
    private bool _isEditing;
    private NodeShape _shape = NodeShape.Rectangle;
    private List<string> _childNodeIds = new();
    private string? _parentNodeId;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _modifiedAt = DateTime.UtcNow;

    [JsonPropertyName("id")]
    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get => _text;
        set
        {
            if (SetProperty(ref _text, value))
            {
                ModifiedAt = DateTime.UtcNow;
            }
        }
    }

    [JsonPropertyName("x")]
    public double X
    {
        get => _x;
        set => SetProperty(ref _x, value);
    }

    [JsonPropertyName("y")]
    public double Y
    {
        get => _y;
        set => SetProperty(ref _y, value);
    }

    [JsonPropertyName("width")]
    public double Width
    {
        get => _width;
        set => SetProperty(ref _width, value);
    }

    [JsonPropertyName("height")]
    public double Height
    {
        get => _height;
        set => SetProperty(ref _height, value);
    }

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor
    {
        get => _backgroundColor;
        set => SetProperty(ref _backgroundColor, value);
    }

    [JsonPropertyName("textColor")]
    public string TextColor
    {
        get => _textColor;
        set => SetProperty(ref _textColor, value);
    }

    [JsonPropertyName("borderColor")]
    public string BorderColor
    {
        get => _borderColor;
        set => SetProperty(ref _borderColor, value);
    }

    [JsonPropertyName("borderThickness")]
    public double BorderThickness
    {
        get => _borderThickness;
        set => SetProperty(ref _borderThickness, value);
    }

    [JsonPropertyName("cornerRadius")]
    public double CornerRadius
    {
        get => _cornerRadius;
        set => SetProperty(ref _cornerRadius, value);
    }

    [JsonPropertyName("fontSize")]
    public int FontSize
    {
        get => _fontSize;
        set => SetProperty(ref _fontSize, value);
    }

    [JsonPropertyName("fontFamily")]
    public string FontFamily
    {
        get => _fontFamily;
        set => SetProperty(ref _fontFamily, value);
    }

    [JsonIgnore]
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    [JsonIgnore]
    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    [JsonPropertyName("shape")]
    public NodeShape Shape
    {
        get => _shape;
        set => SetProperty(ref _shape, value);
    }

    [JsonPropertyName("childNodeIds")]
    public List<string> ChildNodeIds
    {
        get => _childNodeIds;
        set => SetProperty(ref _childNodeIds, value);
    }

    [JsonPropertyName("parentNodeId")]
    public string? ParentNodeId
    {
        get => _parentNodeId;
        set => SetProperty(ref _parentNodeId, value);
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

    public event PropertyChangedEventHandler? PropertyChanged;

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

    public void AddChild(string childId)
    {
        if (!ChildNodeIds.Contains(childId))
        {
            ChildNodeIds.Add(childId);
            ModifiedAt = DateTime.UtcNow;
            OnPropertyChanged(nameof(ChildNodeIds));
        }
    }

    public void RemoveChild(string childId)
    {
        if (ChildNodeIds.Remove(childId))
        {
            ModifiedAt = DateTime.UtcNow;
            OnPropertyChanged(nameof(ChildNodeIds));
        }
    }

    public MindMapNode Clone()
    {
        return new MindMapNode
        {
            Id = Guid.NewGuid().ToString(), // New ID for clone
            Text = Text,
            X = X + 20, // Offset position slightly
            Y = Y + 20,
            Width = Width,
            Height = Height,
            BackgroundColor = BackgroundColor,
            TextColor = TextColor,
            BorderColor = BorderColor,
            BorderThickness = BorderThickness,
            CornerRadius = CornerRadius,
            FontSize = FontSize,
            FontFamily = FontFamily,
            Shape = Shape,
            ChildNodeIds = new List<string>(), // Don't clone relationships
            ParentNodeId = null,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };
    }
}

