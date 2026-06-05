using System;

namespace SlackOff;

public enum UpdatePhase
{
    Installing,
    Restarting
}

public class UpdateEngine
{
    private readonly double _totalMinutes;
    private readonly Random _random = new();
    private DateTime _startTime;
    private DateTime _lastJumpTime;
    private double _stallUntil;
    private double _currentProgress = 1.0;
    private int _cycleCount = 0;

    public double CurrentProgress => _currentProgress;
    public int CurrentUpdateNumber { get; private set; }
    public int TotalUpdates { get; private set; }
    public UpdatePhase Phase { get; private set; } = UpdatePhase.Installing;
    public string StatusText { get; private set; } = "正在安装 Windows 更新...";
    public DateTime PhaseStartTime { get; private set; }

    public event Action? ProgressChanged;

    public UpdateEngine(double totalMinutes)
    {
        _totalMinutes = totalMinutes;
        TotalUpdates = _random.Next(18, 45);
    }

    public void Start()
    {
        _startTime = DateTime.Now;
        _lastJumpTime = DateTime.Now;
        _currentProgress = 1.0;
        _stallUntil = 0;
        _cycleCount = 0;
        Phase = UpdatePhase.Installing;
        PhaseStartTime = DateTime.Now;
        StatusText = "正在安装 Windows 更新...";
    }

    public void Tick()
    {
        double elapsed = (DateTime.Now - _startTime).TotalMinutes;

        if (Phase == UpdatePhase.Restarting)
        {
            double restartElapsed = (DateTime.Now - PhaseStartTime).TotalSeconds;
            if (restartElapsed >= _random.Next(8, 20))
            {
                StartNewCycle();
            }
            ProgressChanged?.Invoke();
            return;
        }

        if (_currentProgress >= 99.0 || elapsed >= _totalMinutes * 1.1)
        {
            if (_currentProgress >= 99.0 || elapsed >= _totalMinutes * 1.15)
            {
                EnterRestartPhase();
                ProgressChanged?.Invoke();
                return;
            }
        }

        if (elapsed < _stallUntil)
            return;

        double t = elapsed / _totalMinutes;
        double baseProgress = 1.0 + 98.0 * (3 * t * t - 2 * t * t * t);

        if (_random.NextDouble() < 0.025)
        {
            _stallUntil = elapsed + _random.NextDouble() * 2.5;
        }

        double timeSinceJump = (DateTime.Now - _lastJumpTime).TotalSeconds;
        if (_random.NextDouble() < 0.008 && timeSinceJump > 30)
        {
            baseProgress += _random.NextDouble() * 4.0;
            _lastJumpTime = DateTime.Now;
        }

        if (_random.NextDouble() < 0.002 && TotalUpdates < 80)
        {
            TotalUpdates += _random.Next(1, 4);
        }

        _currentProgress = Math.Clamp(baseProgress, 0.1, 99.9);

        int newNum = (int)(_currentProgress / 100.0 * TotalUpdates) + 1;
        CurrentUpdateNumber = Math.Clamp(newNum, 1, TotalUpdates);

        ProgressChanged?.Invoke();
    }

    private void EnterRestartPhase()
    {
        Phase = UpdatePhase.Restarting;
        PhaseStartTime = DateTime.Now;
        StatusText = "正在重新启动...";
    }

    private void StartNewCycle()
    {
        _cycleCount++;
        _currentProgress = 1.0;
        Phase = UpdatePhase.Installing;
        PhaseStartTime = DateTime.Now;
        TotalUpdates = _random.Next(20, 50) + _cycleCount * 2;
        CurrentUpdateNumber = 1;
        StatusText = "正在安装 Windows 更新...";
        _startTime = DateTime.Now;
        _stallUntil = 0;
    }
}
