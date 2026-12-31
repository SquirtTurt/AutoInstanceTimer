using AutoInstanceTimer;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using SamplePlugin.Windows;

namespace SamplePlugin;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;

    private const string CommandName = "/autoinstancetimer";

    public Configuration Configuration { get; }

    private readonly WindowSystem _windowSystem = new("AutoInstanceTimer");

    private readonly TimerManager _timerManager;
    private readonly HousingService _housingService;

    private readonly ConfigWindow _configWindow;
    private readonly MainWindow _mainWindow;

    private bool _disposed;

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration
            ?? new Configuration();

        _timerManager = new TimerManager();
        _housingService = new HousingService();

        _configWindow = new ConfigWindow(this);
        _mainWindow = new MainWindow(_timerManager, _housingService);

        _windowSystem.AddWindow(_configWindow);
        _windowSystem.AddWindow(_mainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Configure your housing timer."
        });

        PluginInterface.UiBuilder.Draw += _windowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;

        Log.Information("AutoInstanceTimer loaded.");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        // Prevent further commands and UI callbacks.
        CommandManager.RemoveHandler(CommandName);

        PluginInterface.UiBuilder.Draw -= _windowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;

        // Remove and dispose windows.
        _windowSystem.RemoveAllWindows();

        _configWindow.Dispose();
        _mainWindow.Dispose();

        // Dispose services after their dependants.
        _housingService.Dispose();
        _timerManager.Dispose();

        Log.Information("AutoInstanceTimer unloaded.");
    }

    private void OnCommand(string command, string args)
    {
        ToggleMainUi();
    }

    public void ToggleConfigUi()
    {
        if (!_disposed)
            _configWindow.Toggle();
    }

    public void ToggleMainUi()
    {
        if (!_disposed)
            _mainWindow.Toggle();
    }
}
