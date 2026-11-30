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
    public TitleRarity MinimumRarity { get; set; } = TitleRarity.Rare;

    public bool ReduceFlashing { get; set; } = true;

    public bool AnimateUltimate { get; set; } = true;
    public float RainbowSpeed { get; set; } = 0.35f;
    public int AnimationFps { get; set; } = 20;
    public int AnimatedPlatesLimit { get; set; } = 20;

    public void Initialize(IDalamudPluginInterface pluginInterface)
    {
        _pluginInterface = pluginInterface;
    }

    public void Save()
    {
        _pluginInterface.SavePluginConfig(this);
    }
}
