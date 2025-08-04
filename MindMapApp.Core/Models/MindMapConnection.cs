using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace MindMapApp.Core.Models;

public class MindMapConnection : INotifyPropertyChanged
{
    private string _id = Guid.NewGuid().ToString();
    private string _sourceNodeId = string.Empty;
    private string _targetNodeId = string.Empty;
    private string _color = "#605E5C";
    private double _thickness = 2;
    private ConnectionStyle _style = ConnectionStyle.Curved;
    private string _label = string.Empty;
    private bool _isSelected;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _modifiedAt = DateTime.UtcNow;

    [JsonPropertyName("id")]
    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    [JsonPropertyName("sourceNodeId")]
    public string SourceNodeId
    {
        get => _sourceNodeId;
        set => SetProperty(ref _sourceNodeId, value);
    }

    [JsonPropertyName("targetNodeId")]
    public string TargetNodeId
    {
        get => _targetNodeId;
        set => SetProperty(ref _targetNodeId, value);
    }

    [JsonPropertyName("color")]
    public string Color
    {
        get => _color;
        set => SetProperty(ref _color, value);
    }

    [JsonPropertyName("thickness")]
    public double Thickness
    {
        get => _thickness;
        set => SetProperty(ref _thickness, value);
    }

    [JsonPropertyName("style")]
    public ConnectionStyle Style
    {
        get => _style;
        set => SetProperty(ref _style, value);
    }

    [JsonPropertyName("label")]
    public string Label
    {
        get => _label;
        set
        {
            if (SetProperty(ref _label, value))
            {
                ModifiedAt = DateTime.UtcNow;
            }
        }
    }

    [JsonIgnore]
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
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
}

public enum ConnectionStyle
{
    Straight,
    Curved,
    Orthogonal,
    Bezier
}

