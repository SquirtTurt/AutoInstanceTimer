using Dalamud.Plugin.Services;
using SamplePlugin;
using System;
using System.Globalization;
using System.IO;

namespace AutoInstanceTimer;

public sealed class TimerManager : IDisposable
{
    private static readonly TimeSpan Duration = TimeSpan.FromDays(2);
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(1);

    private readonly IClientState _clientState = Plugin.ClientState;
    private readonly IFramework _framework = Plugin.Framework;
    private readonly string _configPath;

    private DateTime _nextCheck = DateTime.MinValue;
    private bool _notificationSent;
    private bool _disposed;

    public TimerManager()
    {
        var configDirectory = Plugin.PluginInterface.GetPluginConfigDirectory();

        Directory.CreateDirectory(configDirectory);

        _configPath = Path.Combine(configDirectory, "timer.txt");

        _framework.Update += OnUpdate;
    }

    private void OnUpdate(IFramework framework)
    {
        if (_disposed || !_clientState.IsLoggedIn || _notificationSent)
            return;

        var now = DateTime.UtcNow;

        if (now < _nextCheck)
            return;

        _nextCheck = now + CheckInterval;

        if (GetTimeLeft() > TimeSpan.Zero)
            return;

        _notificationSent = true;

        Plugin.ChatGui.Print(
            "AutoInstanceTimer: Housing timer has expired!");
    }

    public void SetTime()
    {
        SaveTime(DateTime.UtcNow);
    }

    public void SetTimeDebug()
    {
        SaveTime(DateTime.UtcNow - Duration + TimeSpan.FromSeconds(10));
    }

    private void SaveTime(DateTime time)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        File.WriteAllText(
            _configPath,
            time.ToString("O", CultureInfo.InvariantCulture));

        _notificationSent = false;
        _nextCheck = DateTime.MinValue;
    }

    private DateTime GetTime()
    {
        if (File.Exists(_configPath) &&
            DateTime.TryParseExact(
                File.ReadAllText(_configPath),
                "O",
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var savedTime))
        {
            return savedTime.ToUniversalTime();
        }

        var now = DateTime.UtcNow;

        SaveTime(now);

        return now;
    }

    public TimeSpan GetTimeLeft()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return GetTime() + Duration - DateTime.UtcNow;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        _framework.Update -= OnUpdate;
    }
}
