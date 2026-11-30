using System.Numerics;
using NiceTitle.Models;
using NiceTitle.Utils;

namespace NiceTitle.UI;

public readonly record struct RarityStyle(Vector4 Text, Vector4 Edge);

public static class RarityPalette
{
    private static readonly RarityStyle Common = new(ColorUtils.Rgb(0xFFFFFF), ColorUtils.Rgb(0x000000));
    private static readonly RarityStyle Rare = new(ColorUtils.Rgb(0x5FA8FF), ColorUtils.Rgb(0x0B2E5E));
    private static readonly RarityStyle Epic = new(ColorUtils.Rgb(0xD4A0FF), ColorUtils.Rgb(0x3D1060));
    private static readonly RarityStyle Legendary = new(ColorUtils.Rgb(0xFFD873), ColorUtils.Rgb(0x6E4100));
    private static readonly RarityStyle Ultimate = new(ColorUtils.Rgb(0xFFFFFF), ColorUtils.Rgb(0x2A1240));

    public static RarityStyle Of(TitleRarity rarity) => rarity switch
    {
        TitleRarity.Rare => Rare,
        TitleRarity.Epic => Epic,
        TitleRarity.Legendary => Legendary,
        TitleRarity.Ultimate => Ultimate,
        _ => Common
    };
}
