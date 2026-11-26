using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private bool _isRunning;
    private bool _isPaused;
    private bool _isWorkPhase = true;
    private int _remainingSeconds = 25 * 60;
    private int _cycles;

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
            _isPaused = true;
            StartPauseButton.Content = "Start";
            return;
        }

        if (!TryReadMinutes(out int workMinutes, out int breakMinutes))
        {
            return;
        }

        if (!_isPaused || _remainingSeconds <= 0)
        {
            _remainingSeconds = (_isWorkPhase ? workMinutes : breakMinutes) * 60;
        }

        ValidationText.Text = string.Empty;
        _timer.Start();
        _isRunning = true;
        _isPaused = false;
        StartPauseButton.Content = "Pauza";
        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isPaused = false;
        _isWorkPhase = true;
        StartPauseButton.Content = "Start";

        if (TryReadMinutes(out int workMinutes, out _))
        {
            _remainingSeconds = workMinutes * 60;
            ValidationText.Text = string.Empty;
        }
        else
        {
            _remainingSeconds = 25 * 60;
        }

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            int breakMinutes = ParseMinutesOrDefault(BreakMinutesBox.Text, 5);
            _remainingSeconds = breakMinutes * 60;
            UpdateDisplay();
            // Break starts automatically without stopping the timer.
            return;
        }

        // Break finished: return to work phase and pause until user starts next cycle.
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        StartPauseButton.Content = "Start";
        int workMinutes = ParseMinutesOrDefault(WorkMinutesBox.Text, 25);
        _remainingSeconds = workMinutes * 60;
        UpdateDisplay();
    }

    private bool TryReadMinutes(out int workMinutes, out int breakMinutes)
    {
        workMinutes = 25;
        breakMinutes = 5;

        if (!int.TryParse(WorkMinutesBox.Text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out workMinutes) || workMinutes <= 0)
        {
            ValidationText.Text = "Podaj poprawną całkowitą liczbę minut pracy (> 0).";
            return false;
        }

        if (!int.TryParse(BreakMinutesBox.Text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out breakMinutes) || breakMinutes <= 0)
        {
            ValidationText.Text = "Podaj poprawną całkowitą liczbę minut przerwy (> 0).";
            return false;
        }

        return true;
    }

    private static int ParseMinutesOrDefault(string? raw, int fallback)
    {
        if (int.TryParse(raw?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int parsed) && parsed > 0)
        {
            return parsed;
        }
        return fallback;
    }

    private void UpdateDisplay()
    {
        int totalMinutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimerText.Text = $"{totalMinutes:00}:{seconds:00}";
        PhaseText.Text = _isWorkPhase ? "Faza: Praca" : "Faza: Przerwa";
        CyclesText.Text = $"Skończone cykle: {_cycles}";
    }
}
