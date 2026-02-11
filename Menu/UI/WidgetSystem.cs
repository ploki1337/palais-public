using ImGuiNET;
using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    private readonly IRenderer _renderer;
    private readonly IInputService _input;
    private readonly AnimationController _anim;

    private float _curX, _curY, _curW;
    private Action? _overlay;
    private bool _blockInput = false;

    private string? _activeItem = null;
    private string? _activeComboID = null;
    private int _activePickerID = -1;
    private string? _activeTextboxID = null;

    private int _cursorPos = 0;
    private int _selectionStart = 0;
    private int _selectionEnd = 0;
    private float _textScroll = 0f;

    private double _lastKeyPressTime;
    private ImGuiKey _lastKey;
    private const double RepeatDelay = 0.4;
    private const double RepeatRate = 0.05;

    public Theme CurrentTheme { get; set; } = Theme.Dark;
    private float _deltaTime;
    private double _totalTime;

    private string? _currentPanelID;
    private float _panelStartY;
    private float _panelMaxHeight;
    private readonly Dictionary<string, float> _scrollStates = new();
    private readonly Dictionary<string, float> _contentHeights = new();

    public bool IsInteracting => _overlay != null || _activeItem != null || _activePickerID != -1 || _activeComboID != null || _activeTextboxID != null;

    public WidgetSystem(IRenderer renderer, IInputService input, AnimationController anim)
    {
        _renderer = renderer;
        _input = input;
        _anim = anim;
    }

    public void BeginFrame(float deltaTime)
    {
        _deltaTime = deltaTime;
        _totalTime += deltaTime;
    }

    public void RenderOverlay()
    {
        if (_overlay != null)
        {
            _blockInput = true;
            _overlay.Invoke();
            if (!_input.IsMouseDown) _activePickerID = -1;
        }
        else
        {
            _blockInput = false;
        }
    }
}