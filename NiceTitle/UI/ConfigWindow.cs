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
    private const string PreviewTitle = "Saint of the Firmament";
    private static readonly string[] RarityNames = Enum.GetNames<TitleRarity>();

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

        ImGui.SetNextWindowSize(new Vector2(360, 0), ImGuiCond.Always);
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

        var minimum = (int)_configuration.MinimumRarity;
        if (ImGui.Combo("Minimum rarity", ref minimum, RarityNames, RarityNames.Length))
            Apply(() => _configuration.MinimumRarity = (TitleRarity)minimum);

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
        ImGui.TextDisabled("Preview");
        var quoted = $"{TitleStyler.LeftQuote}{PreviewTitle}{TitleStyler.RightQuote}";
        foreach (var rarity in Enum.GetValues<TitleRarity>())
        {
            ImGui.TextUnformatted($"{rarity,-10}");
            ImGui.SameLine(110);
            if (rarity != TitleRarity.Ultimate)
                ImGui.TextColored(RarityPalette.Of(rarity).Text, quoted);
            else
                DrawRainbowLetters(quoted, _configuration.AnimateUltimate ? _colorizer.Phase() : 0f);
        }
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
        ImGui.TextDisabled($"Data: FFXIV Collect snapshot {generated}");
        ImGui.TextDisabled($"{_rarityTable.MatchedCount} of {_rarityTable.BakedCount} titles matched to the game");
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
