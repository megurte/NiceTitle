using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using Dalamud.Game.Text.SeStringHandling;
using NiceTitle.Models;
using NiceTitle.Utils;

namespace NiceTitle.UI;

public readonly record struct TitleLook(SeString LeftQuote, SeString Text, SeString RightQuote);

public class TitleStyler
{
    public const string LeftQuote = "《";
    public const string RightQuote = "》";

    private const float RainbowSaturation = 0.5f;
    private const float RainbowValue = 1f;
    private const float RainbowLetterStep = 0.07f;

    private readonly Dictionary<(string Text, TitleRarity Rarity), TitleLook> _cache = new();

    public TitleLook Static(string text, TitleRarity rarity)
    {
        if (_cache.TryGetValue((text, rarity), out var cached))
            return cached;

        var built = rarity == TitleRarity.Ultimate ? Rainbow(text, 0f) : Solid(text, rarity);
        _cache[(text, rarity)] = built;
        return built;
    }

    public TitleLook Animated(string text, float phase)
    {
        return Rainbow(text, phase);
    }

    public static Vector4 RainbowColor(int letterIndex, float phase)
    {
        return ColorUtils.Hsv(phase - (letterIndex * RainbowLetterStep), RainbowSaturation, RainbowValue);
    }

    private static TitleLook Solid(string text, TitleRarity rarity)
    {
        var style = RarityPalette.Of(rarity);
        return new TitleLook(
            Colored(LeftQuote, style.Text, style.Edge),
            Colored(text, style.Text, style.Edge),
            Colored(RightQuote, style.Text, style.Edge));
    }

    private static TitleLook Rainbow(string text, float phase)
    {
        var edge = RarityPalette.Of(TitleRarity.Ultimate).Edge;
        var builder = new Lumina.Text.SeStringBuilder();
        builder.PushEdgeColorRgba(edge);

        var letters = StringInfo.GetTextElementEnumerator(text);
        var index = 0;
        while (letters.MoveNext())
        {
            builder.PushColorRgba(RainbowColor(index, phase));
            builder.Append(letters.GetTextElement());
            builder.PopColor();
            index++;
        }

        builder.PopEdgeColor();
        return new TitleLook(
            Colored(LeftQuote, RainbowColor(-1, phase), edge),
            SeString.Parse(builder.ToArray()),
            Colored(RightQuote, RainbowColor(index, phase), edge));
    }

    private static SeString Colored(string text, Vector4 color, Vector4 edge)
    {
        var builder = new Lumina.Text.SeStringBuilder();
        builder.PushEdgeColorRgba(edge);
        builder.PushColorRgba(color);
        builder.Append(text);
        builder.PopColor();
        builder.PopEdgeColor();
        return SeString.Parse(builder.ToArray());
    }
}
