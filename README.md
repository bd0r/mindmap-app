# MindMapApp - AI-Powered Mind Mapping Application

A modern Windows desktop application for creating intelligent mind maps with local AI integration, built using WinUI 3 and .NET 8.

## Features

### Core Functionality
- **Interactive Mind Map Creation**: Drag-and-drop interface for creating and editing mind map nodes
- **Multiple Node Shapes**: Rectangle, circle, diamond, hexagon, and more
- **Flexible Connections**: Curved, straight, and orthogonal connection styles
- **Rich Formatting**: Customizable colors, fonts, and styling options
- **Infinite Canvas**: Zoom and pan across large mind maps

### AI Integration
- **Idea-to-MindMap Conversion**: Describe your idea in natural language and let AI generate the mind map structure
- **Local AI Processing**: All AI operations run locally for privacy and offline functionality
- **Smart Suggestions**: AI-powered recommendations for expanding your mind maps
- **Intelligent Organization**: Automatic layout and structure optimization

### Export Capabilities
- **PDF Export**: High-quality vector format perfect for printing and sharing
- **JPG Export**: Compressed image format ideal for web and presentations
- **Customizable Quality**: Adjustable resolution and quality settings
- **Batch Export**: Export multiple mind maps simultaneously

### Modern User Experience
- **Fluent Design**: Native Windows 11 look and feel with acrylic transparency
- **Responsive Interface**: Adapts to different screen sizes and resolutions
- **Keyboard Shortcuts**: Comprehensive shortcut system for power users
- **Touch Support**: Full touch and pen input support for modern devices
- **Accessibility**: High contrast mode and screen reader compatibility

## System Requirements

- **Operating System**: Windows 10 version 1809 (build 17763) or later
- **Framework**: .NET 8.0 Runtime
- **Memory**: 4 GB RAM minimum, 8 GB recommended
- **Storage**: 500 MB available space
- **Graphics**: DirectX 11 compatible graphics card

## Installation

### Prerequisites
1. Install [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Ensure Windows 10/11 is up to date

### From Release Package
1. Download the latest release from the [Releases](releases) page
2. Extract the ZIP file to your desired location
3. Run `MindMapApp.exe`

### From Source
1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/MindMapApp.git
   cd MindMapApp
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the application:
   ```bash
   dotnet build --configuration Release
   ```

4. Run the application:
   ```bash
   dotnet run --project MindMapApp
   ```

## Project Structure

```
MindMapApp/
├── MindMapApp/                 # Main WinUI 3 application
│   ├── Views/                  # XAML views and pages
│   ├── ViewModels/             # MVVM view models
│   ├── Controls/               # Custom user controls
│   ├── Styles/                 # XAML styles and themes
│   ├── Converters/             # Value converters
│   ├── Helpers/                # Utility classes
│   └── Services/               # UI-specific services
├── MindMapApp.Core/            # Core business logic
│   ├── Models/                 # Data models
│   ├── Services/               # Business services
│   ├── Interfaces/             # Service contracts
│   ├── Enums/                  # Enumerations
│   └── Extensions/             # Extension methods
├── MindMapApp.AI/              # AI integration layer
│   ├── Models/                 # AI-specific models
│   ├── Services/               # AI services
│   ├── Interfaces/             # AI service contracts
│   └── Processors/             # AI processing logic
├── Assets/                     # Application assets
├── Documentation/              # Project documentation
└── README.md                   # This file
```

## Architecture

### Technology Stack
- **Frontend**: WinUI 3 with XAML
- **Backend**: .NET 8.0 with C#
- **AI Framework**: ONNX Runtime with local models
- **Graphics**: Win2D for high-performance rendering
- **Patterns**: MVVM with CommunityToolkit.Mvvm
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection

### Key Components

#### MindMapApp (UI Layer)
- **MainWindow**: Primary application window
- **MindMapCanvasView**: Interactive mind map editing surface
- **AIAssistantView**: AI integration panel
- **ExportDialog**: Export configuration interface

#### MindMapApp.Core (Business Layer)
- **MindMapService**: Core mind map operations
- **FileService**: File I/O operations
- **ExportService**: PDF and image export functionality

#### MindMapApp.AI (AI Layer)
- **AIService**: Main AI coordination service
- **EmbeddingService**: Text embedding generation
- **ModelProcessor**: Local model inference

## Usage

### Creating a New Mind Map
1. Click "New Mind Map" in the sidebar
2. Double-click on the canvas to create your first node
3. Type your central idea
4. Press Enter to confirm

### Using AI Assistant
1. Click the "AI Assistant" button in the toolbar
2. Describe your idea in the text area
3. Click "Generate Mind Map" to create the structure
4. Review and modify the generated nodes as needed

### Exporting Mind Maps
1. Click "Export" in the sidebar
2. Choose your preferred format (PDF or JPG)
3. Adjust quality and resolution settings
4. Select output location and click "Export"

### Keyboard Shortcuts
- `Ctrl+N`: New mind map
- `Ctrl+O`: Open mind map
- `Ctrl+S`: Save mind map
- `Ctrl+E`: Export mind map
- `Delete`: Delete selected nodes/connections
- `Ctrl+Z`: Undo
- `Ctrl+Y`: Redo
- `Ctrl+A`: Select all
- `F11`: Toggle fullscreen

## Configuration

### AI Models
The application uses local AI models stored in the `Models/` directory. Default models are downloaded automatically on first run. You can configure model settings in `appsettings.json`:

```json
{
  "AI": {
    "EmbeddingModel": "all-MiniLM-L6-v2",
    "LanguageModel": "phi-3-mini-4k-instruct",
    "MaxTokens": 2048,
    "Temperature": 0.7
  }
}
```

### Application Settings
Customize the application behavior in `appsettings.json`:

```json
{
  "App": {
    "AutoSave": true,
    "AutoSaveInterval": 300,
    "DefaultCanvasSize": 2000,
    "MaxUndoSteps": 50,
    "Theme": "System"
  }
}
```

## Development

### Prerequisites for Development
- Visual Studio 2022 (17.8 or later) with:
  - .NET desktop development workload
  - Windows App SDK
- Windows 11 SDK (10.0.22621.0 or later)

### Building from Source
1. Open `MindMapApp.sln` in Visual Studio
2. Restore NuGet packages
3. Set `MindMapApp` as the startup project
4. Build and run (F5)

### Contributing
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Code Style
- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation for public APIs
- Write unit tests for new functionality

## Troubleshooting

### Common Issues

#### Application Won't Start
- Ensure .NET 8.0 Runtime is installed
- Check Windows version compatibility
- Run as administrator if needed

#### AI Features Not Working
- Verify AI models are downloaded in `Models/` directory
- Check available system memory (AI requires 4GB+ RAM)
- Ensure antivirus isn't blocking model files

#### Export Fails
- Check write permissions to output directory
- Ensure sufficient disk space
- Try exporting to a different location

### Performance Optimization
- Close other memory-intensive applications
- Reduce mind map complexity for better performance
- Adjust AI model settings for faster processing

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Microsoft for WinUI 3 and Windows App SDK
- ONNX Runtime team for local AI capabilities
- Community contributors and testers
- Open source AI model providers

## Support

- **Documentation**: [Wiki](wiki)
- **Issues**: [GitHub Issues](issues)
- **Discussions**: [GitHub Discussions](discussions)
- **Email**: support@mindmapapp.com

## Roadmap

### Version 1.1 (Planned)
- [ ] Cloud synchronization
- [ ] Real-time collaboration
- [ ] Mobile companion app
- [ ] Advanced AI models

### Version 1.2 (Future)
- [ ] Plugin system
- [ ] Custom themes
- [ ] Voice input
- [ ] Advanced analytics

---

**MindMapApp** - Transforming ideas into visual insights with the power of AI.

