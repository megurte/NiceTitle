using System.Collections.Generic;

namespace NiceTitle.Models;

public sealed class BakedTitles
{
    public string Generated { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public Dictionary<TitleRarity, float> Thresholds { get; set; } = new();
    public List<BakedTitle> Titles { get; set; } = new();
}

public sealed class BakedTitle
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FemaleName { get; set; } = string.Empty;
    public float Owned { get; set; }
    public TitleRarity Rarity { get; set; }
}

public readonly record struct TitleRarityInfo(uint TitleId, TitleRarity Rarity, float Owned);
