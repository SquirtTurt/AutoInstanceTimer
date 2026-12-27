using AutoInstanceTimer;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using Lumina.Excel.Sheets;
using System;
using System.Numerics;

namespace SamplePlugin.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly TimerManager _timerManager;
    private readonly HousingService _housingService;
    private readonly Plugin _plugin;


    // We give this window a hidden ID using ##.
    // The user will see "AutoInstanceTimer#" as window title,
    // but for ImGui the ID is "AutoInstanceTimer###With a hidden ID"
    public MainWindow(Plugin plugin, TimerManager timerManager, HousingService housingService)
        : base("AutoInstanceTimer##With a hidden ID", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
        _timerManager = timerManager;
        _housingService = housingService;
        _housingService.HouseEntered += OnHouseEntered;
        _plugin = plugin;
    }

    private void OnHouseEntered()
    {
        Plugin.ChatGui.Print("AutoInstanceTimer: Entered house, Timer reset.");
        _timerManager.SetTime();
    }

    public void Dispose() { }

    public override void Draw()
    {
        if (ImGui.Button("SetHouse"))
        {
            PrintHouseInfo();
        }

        // For testing (could probably just add a debug flag but im lazy).
        //if (ImGui.Button("MockTwoDaysPassed"))
        //{
        //    _timerManager.SetTimeDebug();
        //}

        ImGui.Spacing();

        var timeleft = _timerManager.GetTimeLeft();

        if (timeleft < TimeSpan.Zero)
        {
            ImGui.Text("Timer expired!");
        }
        else
        {
            ImGui.Text(
                $"{timeleft.Days}d " +
                $"{timeleft.Hours:D2}h " +
                $"{timeleft.Minutes:D2}m " +
                $"{timeleft.Seconds:D2}s");
        }
    }

    private unsafe void PrintHouseInfo()
    {
        var housingManager = HousingManager.Instance();

        if (housingManager == null || !housingManager->IsInside())
        {
            Plugin.ChatGui.Print($"AutoInstanceTimer: Not in a house");
            return;
        }

        var house = housingManager->GetCurrentIndoorHouseId();

        Plugin.ChatGui.Print($"AutoInstanceTimer: Set house to:");
        Plugin.ChatGui.Print($"World: {Plugin.DataManager.GetExcelSheet<World>().GetRowOrDefault(house.WorldId)?.Name.ToString()}");
        Plugin.ChatGui.Print($"Territory: {Plugin.DataManager.GetExcelSheet<TerritoryType>().GetRowOrDefault(house.TerritoryTypeId)?.PlaceName.Value.Name.ToString()}");
        Plugin.ChatGui.Print($"Ward: {house.WardIndex + 1}");
        Plugin.ChatGui.Print($"Plot: {house.PlotIndex + 1}");

        _housingService.SaveHouseId(house.Id);

    }
}
