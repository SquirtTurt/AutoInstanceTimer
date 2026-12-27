using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using SamplePlugin;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace AutoInstanceTimer;

public class TimerManager
{
    private static string ConfigPath =>
    Path.Combine(
        Plugin.PluginInterface.GetPluginConfigDirectory(),
        "timer.txt");

    private readonly TimeSpan _duration = TimeSpan.FromDays(2);
    private DateTime _nextCheck = DateTime.MinValue;
    private bool _notificationSent;
    private readonly IClientState _clientState = Plugin.ClientState;


    public TimerManager()
        {

        Plugin.Framework.Update += OnUpdate;
    }
    private void OnUpdate(IFramework framework)
    {
        if (DateTime.UtcNow < _nextCheck)
            return;

        _nextCheck = DateTime.UtcNow.AddSeconds(1);

        var hasExpired = GetTimeLeft() < TimeSpan.Zero;

        if (!_clientState.IsLoggedIn)
            return;

        if (_notificationSent || !hasExpired)
            return;

        _notificationSent = true;

        Plugin.ChatGui.Print("AutoInstanceTimer: Housing timer has expired!");
    }

    public void SetTime()
    {
        File.WriteAllText(ConfigPath, DateTime.UtcNow.ToString("O"));
        _notificationSent = false;
    }

    private DateTime GetTime()
    {
        if (!File.Exists(ConfigPath))
        {
            SetTime();
            return DateTime.UtcNow;
        }

        return DateTime.Parse(
            File.ReadAllText(ConfigPath),
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind);
    }

    public void SetTimeDebug()
    {
        File.WriteAllText(ConfigPath, (DateTime.UtcNow - TimeSpan.FromDays(2) + TimeSpan.FromSeconds(10)).ToString("O"));
    }

    public TimeSpan GetTimeLeft()
    {
        return GetTime() + _duration - DateTime.Now;
    }
}
