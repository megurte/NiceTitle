using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using NiceTitle.UI;
using WhichMount.ComponentInjector;

namespace NiceTitle;

[InjectFields]
public class CommandHandler : IPluginComponent, IInitializable
{
    private const string ConfigCommand = "/nicetitle";

    [Inject] private IDalamudPluginInterface _pluginInterface;
    [Inject] private ICommandManager _commandManager;
    [Inject] private ConfigWindow _configWindow;
    [Inject] private PlateDebugLog _debugLog;
    [Inject] private IChatGui _chatGui;

    public void Initialize()
    {
        _pluginInterface.UiBuilder.OpenConfigUi += _configWindow.Show;

        _commandManager.AddHandler(ConfigCommand, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Nice Title configuration. \"/nicetitle debug\" toggles nameplate logging."
        });
    }

    private void OnCommand(string command, string arguments)
    {
        if (arguments.Trim() == "debug")
        {
            var enabled = _debugLog.Toggle();
            _chatGui.Print($"Nice Title debug logging {(enabled ? "on" : "off")}");
            return;
        }
        _configWindow.Show();
    }

    public void Release()
    {
        _pluginInterface.UiBuilder.OpenConfigUi -= _configWindow.Show;
        _commandManager.RemoveHandler(ConfigCommand);
    }
}
