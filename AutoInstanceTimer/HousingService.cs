using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;
using SamplePlugin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AutoInstanceTimer;

public class HousingService : IDisposable
{
    private readonly IFramework _framework;
    private ulong _targetHouseId;

    private bool _wasInside;

    public event Action? HouseEntered; 
    
    private string HouseIdPath =>
    Path.Combine(
        Plugin.PluginInterface.GetPluginConfigDirectory(),
        "houseid.txt");

    public HousingService()
    {
        _framework = Plugin.Framework;

        _framework.Update += OnUpdate;

        LoadHouseId();
    }

    private unsafe void OnUpdate(IFramework framework)
    {
        var manager = HousingManager.Instance();

        bool isInside =
            manager != null &&
            manager->IsInside() &&
            manager->GetCurrentIndoorHouseId().Id == _targetHouseId;

        if (isInside == _wasInside)
            return;

        _wasInside = isInside;

        if (isInside)
            HouseEntered?.Invoke();
    }

    public void SaveHouseId(ulong houseId)
    {
        Directory.CreateDirectory(
            Plugin.PluginInterface.GetPluginConfigDirectory());

        File.WriteAllText(HouseIdPath, houseId.ToString());

        _targetHouseId = houseId;
    }

    public ulong? LoadHouseId()
    {
        if (!File.Exists(HouseIdPath))
            return null;

        ulong.TryParse(File.ReadAllText(HouseIdPath), out var targetHouseId);

        _targetHouseId = targetHouseId;

        return _targetHouseId;
    }

    public void Dispose()
    {
        _framework.Update -= OnUpdate;
    }
}
