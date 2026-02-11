using System.Diagnostics;

namespace palais.Menu.Core;

public class EngineTime
{
    private Stopwatch _stopwatch;
    private double _lastFrameTime;

    public float DeltaTime { get; private set; }
    public float TotalTime { get; private set; }

    public EngineTime()
    {
        _stopwatch = Stopwatch.StartNew();
    }

    public void Update()
    {
        double current = _stopwatch.Elapsed.TotalSeconds;
        DeltaTime = (float)(current - _lastFrameTime);

        if (DeltaTime > 0.1f) DeltaTime = 0.1f;

        _lastFrameTime = current;
        TotalTime = (float)current;
    }
}