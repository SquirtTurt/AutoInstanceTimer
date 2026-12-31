using AutoInstanceTimer;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;
using System;
using System.Numerics;

namespace SamplePlugin.Windows;

public sealed class MainWindow : Window, IDisposable
{
    private readonly TimerManager _timerManager;
    private readonly HousingService _housingService;

    private bool _disposed;

    public MainWindow(
        TimerManager timerManager,
        HousingService housingService)
        : base(
            "AutoInstanceTimer###MainWindow",
            ImGuiWindowFlags.NoScrollbar |
            ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        _timerManager = timerManager;
        _housingService = housingService;

        _housingService.HouseEntered += OnHouseEntered;
    }

    private void OnHouseEntered()
    {
        if (_disposed)
            return;

        _timerManager.SetTime();

        Plugin.ChatGui.Print(
            "AutoInstanceTimer: Entered house, timer reset.");
    }

    public override void Draw()
    {
        if (_disposed)
            return;

        if (ImGui.Button("Set House"))
        {
            SetHouse();
        }

#if DEBUG
        if (ImGui.Button("Mock Two Days Passed"))
        {
            _timerManager.SetTimeDebug();
        }
#endif

        ImGui.Spacing();

        DrawTimer();
    }

    private void DrawTimer()
    {
        var timeLeft = _timerManager.GetTimeLeft();

        if (timeLeft <= TimeSpan.Zero)
        {
            ImGui.Text("Timer expired!");
            return;
        }

        ImGui.Text(
            $"{timeLeft.Days}d " +
            $"{timeLeft.Hours:D2}h " +
            $"{timeLeft.Minutes:D2}m " +
            $"{timeLeft.Seconds:D2}s");
    }

    private unsafe void SetHouse()
    {
        var housingManager = HousingManager.Instance();

        if (housingManager == null || !housingManager->IsInside())
        {
            Plugin.ChatGui.Print(
                "AutoInstanceTimer: Not in a house.");
            return;
        }

        var house = housingManager->GetCurrentIndoorHouseId();

        _housingService.SaveHouseId(house.Id);

        var worldName = Plugin.DataManager
            .GetExcelSheet<World>()
            .GetRowOrDefault(house.WorldId)?
            .Name.ToString() ?? "Unknown";

        var territoryName = Plugin.DataManager
            .GetExcelSheet<TerritoryType>()
            .GetRowOrDefault(house.TerritoryTypeId)?
            .PlaceName.Value.Name.ToString() ?? "Unknown";

        Plugin.ChatGui.Print("AutoInstanceTimer: Set house to:");
        Plugin.ChatGui.Print($"World: {worldName}");
        Plugin.ChatGui.Print($"Territory: {territoryName}");
        Plugin.ChatGui.Print($"Ward: {house.WardIndex + 1}");
        Plugin.ChatGui.Print($"Plot: {house.PlotIndex + 1}");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        _housingService.HouseEntered -= OnHouseEntered;

        IsOpen = false;
    }
}
