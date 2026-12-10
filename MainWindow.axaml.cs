using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private int _workDurationSeconds = 25 * 60;
    private int _breakDurationSeconds = 5 * 60;
    private int _remainingSeconds = 25 * 60;
    private int _cycles;
    private bool _isRunning;
    private bool _isBreak;
    private bool _hasStartedPhase;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            UpdateDisplay();
            return;
        }

        if (!_hasStartedPhase)
        {
            ApplyConfiguredDurations();
            _remainingSeconds = _isBreak ? _breakDurationSeconds : _workDurationSeconds;
            _hasStartedPhase = true;
        }

        _isRunning = true;
        _timer.Start();
        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isBreak = false;
        _hasStartedPhase = false;

        ApplyConfiguredDurations();
        _remainingSeconds = _workDurationSeconds;
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;

        if (_remainingSeconds > 0)
        {
            UpdateDisplay();
            return;
        }

        if (!_isBreak)
        {
            _cycles++;
            ApplyConfiguredDurations();
            _isBreak = true;
            _remainingSeconds = _breakDurationSeconds;
            _hasStartedPhase = true;
            UpdateDisplay();
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            _isBreak = false;
            _hasStartedPhase = false;
            ApplyConfiguredDurations();
            _remainingSeconds = _workDurationSeconds;
            UpdateDisplay();
        }
    }

    private void ApplyConfiguredDurations()
    {
        if (TryParseDurationSeconds(WorkMinutesInput.Text, out int workSeconds))
        {
            _workDurationSeconds = workSeconds;
        }

        if (TryParseDurationSeconds(BreakMinutesInput.Text, out int breakSeconds))
        {
            _breakDurationSeconds = breakSeconds;
        }
    }

    private static bool TryParseDurationSeconds(string? text, out int totalSeconds)
    {
        totalSeconds = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (!double.TryParse(text.Trim(), out double minutes))
        {
            return false;
        }

        if (double.IsNaN(minutes) || double.IsInfinity(minutes) || minutes <= 0 || minutes > 1440)
        {
            return false;
        }

        totalSeconds = Math.Max(1, (int)Math.Round(minutes * 60));
        return true;
    }

    private void UpdateDisplay()
    {
        PhaseText.Text = _isBreak ? "Tryb: Przerwa" : "Tryb: Praca";

        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimeText.Text = $"{minutes:00}:{seconds:00}";

        CyclesText.Text = $"Skończone cykle: {_cycles}";
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
    }
}
