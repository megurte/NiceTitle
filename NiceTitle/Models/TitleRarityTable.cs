using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dalamud.Game;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using WhichMount.ComponentInjector;

namespace NiceTitle.Models;

public class TitleRarityTable : IInitializable
{
    private const string ResourceName = "NiceTitle.Resources.titles.json";

    private readonly IDataManager _dataManager;
    private readonly IPluginLog _log;
    private readonly Dictionary<string, TitleRarityInfo> _byText = new(StringComparer.Ordinal);

    public string Generated { get; private set; } = string.Empty;
    public int BakedCount { get; private set; }
    public int MatchedCount { get; private set; }

    private Dictionary<TitleRarity, float> _thresholds = new();

    public TitleRarityTable(IDataManager dataManager, IPluginLog log)
    {
        _dataManager = dataManager;
        _log = log;
    }

    public void Initialize()
    {
        var baked = LoadBaked();
        Generated = baked.Generated;
        _thresholds = baked.Thresholds;
        BakedCount = baked.Titles.Count;
        var byTitleId = MatchToSheet(baked.Titles);
        MatchedCount = byTitleId.Count;
        IndexClientText(byTitleId);
        _log.Info($"Title rarity: {MatchedCount}/{BakedCount} baked titles matched, snapshot {Generated}");
    }

    public bool TryGet(string titleText, out TitleRarityInfo info)
    {
        return _byText.TryGetValue(titleText, out info);
    }

    public string OwnershipLabel(TitleRarity rarity)
    {
        if (rarity == TitleRarity.Common)
            return _thresholds.TryGetValue(TitleRarity.Rare, out var rare) ? $">= {Percent(rare)}" : string.Empty;
        if (!_thresholds.TryGetValue(rarity, out var upper))
            return string.Empty;
        if (rarity == TitleRarity.Ultimate || !_thresholds.TryGetValue(rarity + 1, out var lower))
            return $"< {Percent(upper)}";
        return $"{Percent(lower)}–{Percent(upper)}";
    }

    private static string Percent(float value) => $"{value.ToString("0.#", CultureInfo.InvariantCulture)}%";

    private static BakedTitles LoadBaked()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
                           ?? throw new InvalidOperationException($"Missing resource {ResourceName}");
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
        return JsonSerializer.Deserialize<BakedTitles>(stream, options) ?? new BakedTitles();
    }

    private Dictionary<uint, TitleRarityInfo> MatchToSheet(List<BakedTitle> baked)
    {
        var sheet = _dataManager.GetExcelSheet<Title>(ClientLanguage.English);
        var rowsByName = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in sheet)
        {
            rowsByName.TryAdd(Normalize(row.Masculine.ExtractText()), row.RowId);
            rowsByName.TryAdd(Normalize(row.Feminine.ExtractText()), row.RowId);
        }

        var result = new Dictionary<uint, TitleRarityInfo>();
        foreach (var title in baked)
        {
            if (!TryFindRow(sheet, rowsByName, title, out var rowId))
                continue;
            result[rowId] = new TitleRarityInfo(rowId, title.Rarity, title.Owned);
        }
        return result;
    }

    private static bool TryFindRow(Lumina.Excel.ExcelSheet<Title> sheet, Dictionary<string, uint> rowsByName, BakedTitle title, out uint rowId)
    {
        if (sheet.TryGetRow(title.Id, out var byId) && SameName(byId, title))
        {
            rowId = title.Id;
            return true;
        }
        return rowsByName.TryGetValue(Normalize(title.Name), out rowId) || rowsByName.TryGetValue(Normalize(title.FemaleName), out rowId);
    }

    private static bool SameName(Title row, BakedTitle title)
    {
        return string.Equals(Normalize(row.Masculine.ExtractText()), Normalize(title.Name), StringComparison.OrdinalIgnoreCase)
               || string.Equals(Normalize(row.Feminine.ExtractText()), Normalize(title.FemaleName), StringComparison.OrdinalIgnoreCase);
    }

    private static string Normalize(string name)
    {
        return name.Trim().Trim('…', '.').Trim();
    }

    private void IndexClientText(Dictionary<uint, TitleRarityInfo> byTitleId)
    {
        var sheet = _dataManager.GetExcelSheet<Title>();
        foreach (var info in byTitleId.Values.OrderByDescending(i => i.Rarity))
        {
            if (!sheet.TryGetRow(info.TitleId, out var row))
                continue;
            AddText(row.Masculine.ExtractText(), info);
            AddText(row.Feminine.ExtractText(), info);
        }
    }

    private void AddText(string text, TitleRarityInfo info)
    {
        if (!string.IsNullOrEmpty(text))
            _byText.TryAdd(text, info);
    }
}
