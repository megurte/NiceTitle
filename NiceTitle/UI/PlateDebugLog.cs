using System.Collections.Generic;
using Dalamud.Game.Gui.NamePlate;
using Dalamud.Plugin.Services;

namespace NiceTitle.UI;

public class PlateDebugLog
{
    private readonly IPluginLog _log;
    private readonly Dictionary<ulong, string> _lastByPlate = new();

    public bool Enabled { get; private set; }

    public PlateDebugLog(IPluginLog log)
    {
        _log = log;
    }

    public bool Toggle()
    {
        Enabled = !Enabled;
        _lastByPlate.Clear();
        _log.Info($"[NiceTitle debug] {(Enabled ? "on" : "off")}");
        return Enabled;
    }

    public void Record(string stage, INamePlateUpdateHandler handler, bool isFullUpdate)
    {
        if (!Enabled)
            return;

        var snapshot =
            $"text={handler.TextColor:X8} edge={handler.EdgeColor:X8} vis={handler.VisibilityFlags:X} draw={handler.DrawFlags:X} " +
            $"upd={handler.UpdateFlags:X} full={isFullUpdate} kind={handler.NamePlateKind} " +
            $"name='{handler.GetFieldAsString(NamePlateStringField.Name)}' title='{handler.GetFieldAsString(NamePlateStringField.Title)}' " +
            $"fc='{handler.GetFieldAsString(NamePlateStringField.FreeCompanyTag)}'";

        var key = handler.GameObjectId;
        var stageKey = $"{stage} {snapshot}";
        if (_lastByPlate.TryGetValue(key, out var last) && last == stageKey)
            return;

        _lastByPlate[key] = stageKey;
        _log.Info($"[NiceTitle debug] {key:X} #{handler.ArrayIndex} {stage}: {snapshot}");
    }
}
