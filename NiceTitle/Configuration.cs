using System;
using Dalamud.Configuration;
using Dalamud.Plugin;
using Newtonsoft.Json;
using NiceTitle.Models;

namespace NiceTitle;

[Serializable]
public class Configuration : IPluginConfiguration
{
    [JsonIgnore][NonSerialized]
    private IDalamudPluginInterface _pluginInterface = null!;

    public int Version { get; set; } = 1;

    public bool Enabled { get; set; } = true;
    public bool ApplyToSelf { get; set; } = true;

    public bool ShowRare { get; set; } = true;
    public bool ShowEpic { get; set; } = true;
    public bool ShowLegendary { get; set; } = true;
    public bool ShowUltimate { get; set; } = true;

    public bool ReduceFlashing { get; set; } = true;

    public bool AnimateUltimate { get; set; } = true;
    public float RainbowSpeed { get; set; } = 0.35f;
    public int AnimationFps { get; set; } = 20;
    public int AnimatedPlatesLimit { get; set; } = 20;

    public bool IsShown(TitleRarity rarity) => rarity switch
    {
        TitleRarity.Rare => ShowRare,
        TitleRarity.Epic => ShowEpic,
        TitleRarity.Legendary => ShowLegendary,
        TitleRarity.Ultimate => ShowUltimate,
        _ => false
    };

    public void SetShown(TitleRarity rarity, bool shown)
    {
        switch (rarity)
        {
            case TitleRarity.Rare: ShowRare = shown; break;
            case TitleRarity.Epic: ShowEpic = shown; break;
            case TitleRarity.Legendary: ShowLegendary = shown; break;
            case TitleRarity.Ultimate: ShowUltimate = shown; break;
        }
    }

    public void Initialize(IDalamudPluginInterface pluginInterface)
    {
        _pluginInterface = pluginInterface;
    }

    public void Save()
    {
        _pluginInterface.SavePluginConfig(this);
    }
}
