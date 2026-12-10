using System;
using System.Collections.Generic;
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
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        WorkMinutesInput.TextChanged += OnDurationInputChanged;
        BreakMinutesInput.TextChanged += OnDurationInputChanged;

        UpdateDisplay();
    }

    private void OnDurationInputChanged(object? sender, TextChangedEventArgs e)
    {
        if (!TryApplyConfiguredDurations())
        {
            return;
        }

        if (!_isRunning && !_hasStartedPhase)
        {
            _remainingSeconds = _isBreak ? _breakDurationSeconds : _workDurationSeconds;
            UpdateDisplay();
        }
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
            if (!TryApplyConfiguredDurations())
            {
                return;
            }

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

        TryApplyConfiguredDurations();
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
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            TryApplyConfiguredDurations();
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
            TryApplyConfiguredDurations();
            _remainingSeconds = _workDurationSeconds;
            UpdateDisplay();
        }
    }

    private bool TryApplyConfiguredDurations()
    {
        bool workValid = TryParseDurationSeconds(WorkMinutesInput.Text, out int workSeconds);
        bool breakValid = TryParseDurationSeconds(BreakMinutesInput.Text, out int breakSeconds);

        if (workValid)
        {
            _workDurationSeconds = workSeconds;
        }

        if (breakValid)
        {
            _breakDurationSeconds = breakSeconds;
        }

        if (!workValid)
        {
            SetValidationError("Nieprawidłowa długość pracy — podaj dodatnią liczbę minut (np. 25 lub 25,5).");
            return false;
        }

        if (!breakValid)
        {
            SetValidationError("Nieprawidłowa długość przerwy — podaj dodatnią liczbę minut (np. 5 lub 2,5).");
            return false;
        }

        SetValidationError(string.Empty);
        return true;
    }

    private void SetValidationError(string message)
    {
        ValidationText.Text = message;
        ValidationText.IsVisible = !string.IsNullOrEmpty(message);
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
