using System;
using System.Globalization;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using NiceTitle.Models;
using NiceTitle.Utils;
using WhichMount.ComponentInjector;

namespace NiceTitle.UI;

#pragma warning disable CA1416

[InjectFields]
public class ConfigWindow : IPluginComponent, IInitializable
{
    private const string PreviewTitle = "Ultimate Legend";
    private const string ReduceFlashingTooltip =
        "Stops animated titles from blinking.\n" +
        "The game redraws a nameplate's text from scratch every time it changes, which shows as a blink.\n" +
        "This turns that off for all nameplates, so their text may look slightly different.\n" +
        "Without it Ultimate titles blink while animating. Turning it off may not fully apply until you relog.";
    private const float RarityLabelOffset = 30f;
    private const float RarityPreviewOffset = 130f;
    private const float RarityOwnershipOffset = 300f;

    [Inject] private IDalamudPluginInterface _pluginInterface;
    [Inject] private NiceTitlePlugin _plugin;
    [Inject] private Configuration _configuration;
    [Inject] private TitleRarityTable _rarityTable;
    [Inject] private NamePlateTitleColorizer _colorizer;

    private bool _showConfig;

    public void Initialize()
    {
        _pluginInterface.UiBuilder.Draw += Draw;
    }

    public void Show() => _showConfig = true;

    private void Draw()
    {
        if (!_showConfig) return;

        ImGui.SetNextWindowSize(new Vector2(400, 0), ImGuiCond.Always);
        if (ImGui.Begin($"{_plugin.Name} configuration", ref _showConfig, ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoResize))
        {
            DrawSettings();
            ImGui.Separator();
            DrawPreview();
            ImGui.Separator();
            DrawSnapshotInfo();
        }
        ImGui.End();
    }

    private void DrawSettings()
    {
        DrawCheckbox("Enabled", _configuration.Enabled, v => _configuration.Enabled = v);
        DrawCheckbox("Color my own title", _configuration.ApplyToSelf, v => _configuration.ApplyToSelf = v);
        DrawCheckbox("Reduce nameplate flashing", _configuration.ReduceFlashing, v => _configuration.ReduceFlashing = v);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(ReduceFlashingTooltip);
        DrawCheckbox("Animate Ultimate titles", _configuration.AnimateUltimate, v => _configuration.AnimateUltimate = v);

        using (ImRaii.Disabled(!_configuration.AnimateUltimate))
        {
            var speed = _configuration.RainbowSpeed;
            if (ImGui.SliderFloat("Rainbow speed", ref speed, 0f, 1.5f, "%.2f"))
                Apply(() => _configuration.RainbowSpeed = speed);

            var fps = _configuration.AnimationFps;
            if (ImGui.SliderInt("Animation FPS", ref fps, 5, 60))
                Apply(() => _configuration.AnimationFps = fps);

            var limit = _configuration.AnimatedPlatesLimit;
            if (ImGui.SliderInt("Max animated plates", ref limit, 1, 50))
                Apply(() => _configuration.AnimatedPlatesLimit = limit);
        }
    }

    private void DrawPreview()
    {
        ImGui.TextDisabled("Rarities");
        var quoted = $"{TitleStyler.LeftQuote}{PreviewTitle}{TitleStyler.RightQuote}";
        foreach (var rarity in Enum.GetValues<TitleRarity>())
            DrawRarityRow(rarity, quoted);
    }

    private void DrawRarityRow(TitleRarity rarity, string quoted)
    {
        var shown = DrawRarityCheckbox(rarity);

        ImGui.SameLine(RarityLabelOffset);
        ImGui.TextUnformatted(rarity.ToString());
        ImGui.SameLine(RarityPreviewOffset);

        if (!shown || rarity == TitleRarity.Common)
            ImGui.TextUnformatted(quoted);
        else if (rarity == TitleRarity.Ultimate)
            DrawRainbowLetters(quoted, _configuration.AnimateUltimate ? _colorizer.Phase() : 0f);
        else
            ImGui.TextColored(RarityPalette.Of(rarity).Text, quoted);

        ImGui.SameLine(RarityOwnershipOffset);
        ImGui.TextDisabled(_rarityTable.OwnershipLabel(rarity));
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Share of FFXIV Collect players who own a title of this rarity");
    }

    private bool DrawRarityCheckbox(TitleRarity rarity)
    {
        if (rarity == TitleRarity.Common)
        {
            var always = true;
            using (ImRaii.Disabled())
                ImGui.Checkbox($"##show{rarity}", ref always);
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip("Always shown: the game's own title look, used for Common and for every hidden rarity");
            return true;
        }

        var shown = _configuration.IsShown(rarity);
        if (ImGui.Checkbox($"##show{rarity}", ref shown))
        {
            var value = shown;
            Apply(() => _configuration.SetShown(rarity, value));
        }
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(shown ? $"Shown: {rarity} titles are colored" : $"Hidden: {rarity} titles look like Common");
        return shown;
    }

    private static void DrawRainbowLetters(string text, float phase)
    {
        var letters = StringInfo.GetTextElementEnumerator(text);
        var index = 0;
        while (letters.MoveNext())
        {
            if (index > 0) ImGui.SameLine(0, 0);
            ImGui.TextColored(TitleStyler.RainbowColor(index - 1, phase), letters.GetTextElement());
            index++;
        }
    }

    private void DrawSnapshotInfo()
    {
        var generated = string.IsNullOrEmpty(_rarityTable.Generated) ? "none" : _rarityTable.Generated;
        ImGui.TextDisabled($"Collect Snapshot {generated}");
        ImGui.TextDisabled("Colors are visible only to you.");
    }

    private void DrawCheckbox(string label, bool currentValue, Action<bool> setValue)
    {
        var value = currentValue;
        if (ImGui.Checkbox(label, ref value))
            Apply(() => setValue(value));
    }

    private void Apply(Action change)
    {
        change();
        _configuration.Save();
        _colorizer.Refresh();
    }

    public void Release()
    {
        _pluginInterface.UiBuilder.Draw -= Draw;
    }
}

#pragma warning restore CA1416
