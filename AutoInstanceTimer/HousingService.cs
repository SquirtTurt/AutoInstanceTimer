using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;
using SamplePlugin;
using System;
using System.Globalization;
using System.IO;

namespace AutoInstanceTimer;

public sealed class HousingService : IDisposable
{
    private readonly IFramework _framework = Plugin.Framework;
    private readonly IClientState _clientState = Plugin.ClientState;
    private readonly string _houseIdPath;

    private ulong? _targetHouseId;

    private bool _wasInside;
    private bool _disposed;

    public event Action? HouseEntered;

    public HousingService()
    {
        var configDirectory = Plugin.PluginInterface.GetPluginConfigDirectory();

        Directory.CreateDirectory(configDirectory);

        _houseIdPath = Path.Combine(configDirectory, "houseid.txt");

        LoadHouseId();

        _framework.Update += OnUpdate;
    }

    private unsafe void OnUpdate(IFramework framework)
    {
        if (_disposed)
            return;

        if (!_clientState.IsLoggedIn || !_targetHouseId.HasValue)
        {
            _wasInside = false;
            return;
        }

        var manager = HousingManager.Instance();

        var isInside =
            manager != null &&
            manager->IsInside() &&
            manager->GetCurrentIndoorHouseId().Id == _targetHouseId.Value;

        if (isInside == _wasInside)
            return;

        _wasInside = isInside;

        if (isInside)
        {
            HouseEntered?.Invoke();
        }
    }

    public void SaveHouseId(ulong houseId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        File.WriteAllText(
            _houseIdPath,
            houseId.ToString(CultureInfo.InvariantCulture));

        if (_targetHouseId != houseId)
        {
            _targetHouseId = houseId;
            _wasInside = false;
        }
    }

    public ulong? LoadHouseId()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        ulong? loadedHouseId = null;

        if (File.Exists(_houseIdPath))
        {
            if (ulong.TryParse(
                File.ReadAllText(_houseIdPath),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var houseId))
            {
                loadedHouseId = houseId;
            }
            else
            {
                Plugin.Log.Warning("Failed to parse saved house ID.");
            }
        }

        if (_targetHouseId != loadedHouseId)
        {
            _targetHouseId = loadedHouseId;
            _wasInside = false;
        }

        return _targetHouseId;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        _framework.Update -= OnUpdate;

        HouseEntered = null;
    }
}
