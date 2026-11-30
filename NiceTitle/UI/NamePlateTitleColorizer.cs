using System.Collections.Generic;
using System.Diagnostics;
using Dalamud.Game.Gui.NamePlate;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Arrays;
using NiceTitle.Models;
using WhichMount.ComponentInjector;

namespace NiceTitle.UI;

public unsafe class NamePlateTitleColorizer : IInitializable, IPluginComponent
{
    private const int PlateTextUpdateFlag = 1;

    private readonly INamePlateGui _namePlateGui;
    private readonly IObjectTable _objectTable;
    private readonly TitleRarityTable _rarityTable;
    private readonly TitleStyler _styler;
    private readonly Configuration _configuration;
    private readonly PlateDebugLog _debugLog;
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    private double _lastAnimationTick;

    public NamePlateTitleColorizer(
        INamePlateGui namePlateGui,
        IObjectTable objectTable,
        TitleRarityTable rarityTable,
        TitleStyler styler,
        Configuration configuration,
        PlateDebugLog debugLog)
    {
        _namePlateGui = namePlateGui;
        _objectTable = objectTable;
        _rarityTable = rarityTable;
        _styler = styler;
        _configuration = configuration;
        _debugLog = debugLog;
    }

    public void Initialize()
    {
        _namePlateGui.OnNamePlateUpdate += OnNamePlateUpdate;
        _namePlateGui.OnDataUpdate += OnDataUpdate;
        _namePlateGui.RequestRedraw();
    }

    public void Refresh()
    {
        _namePlateGui.RequestRedraw();
    }

    public float Phase() => (float)(_clock.Elapsed.TotalSeconds * _configuration.RainbowSpeed);

    private void OnNamePlateUpdate(INamePlateUpdateContext context, IReadOnlyList<INamePlateUpdateHandler> handlers)
    {
        if (!_configuration.Enabled)
            return;

        var localPlayerId = _objectTable.LocalPlayer?.GameObjectId;
        var animated = 0;
        foreach (var handler in handlers)
        {
            if (!TryGetRarity(handler, localPlayerId, out var text, out var rarity))
                continue;

            _debugLog.Record("plate-update", handler, context.IsFullUpdate);
            if (ShouldAnimate(rarity, animated))
            {
                ApplyLook(handler, _styler.Animated(text, Phase()));
                animated++;
            }
            else
            {
                ApplyLook(handler, _styler.Static(text, rarity));
            }
        }
    }

    private void OnDataUpdate(INamePlateUpdateContext context, IReadOnlyList<INamePlateUpdateHandler> handlers)
    {
        if (!_configuration.Enabled || !_configuration.AnimateUltimate || context.IsFullUpdate || !IsAnimationTick())
            return;

        var localPlayerId = _objectTable.LocalPlayer?.GameObjectId;
        var phase = Phase();
        var animated = 0;
        foreach (var handler in handlers)
        {
            if (handler.IsUpdating)
                continue;
            if (!TryGetRarity(handler, localPlayerId, out var text, out var rarity) || !ShouldAnimate(rarity, animated))
                continue;

            _debugLog.Record("animate", handler, context.IsFullUpdate);
            ApplyLook(handler, _styler.Animated(text, phase));
            MarkTextChanged(context, handler);
            animated++;
        }
    }

    private static void ApplyLook(INamePlateUpdateHandler handler, TitleLook look)
    {
        handler.TitleParts.LeftQuote = look.LeftQuote;
        handler.TitleParts.Text = look.Text;
        handler.TitleParts.RightQuote = look.RightQuote;
    }

    private bool IsAnimationTick()
    {
        var now = _clock.Elapsed.TotalSeconds;
        if (now - _lastAnimationTick < 1.0 / _configuration.AnimationFps)
            return false;

        _lastAnimationTick = now;
        return true;
    }

    private bool ShouldAnimate(TitleRarity rarity, int animatedSoFar)
    {
        return rarity == TitleRarity.Ultimate
               && _configuration.AnimateUltimate
               && animatedSoFar < _configuration.AnimatedPlatesLimit;
    }

    private static void MarkTextChanged(INamePlateUpdateContext context, INamePlateUpdateHandler handler)
    {
        var numbers = (NamePlateNumberArray*)context.NumberArrayDataEntryAddress;
        numbers->ObjectData[handler.ArrayIndex].UpdateFlags |= PlateTextUpdateFlag;
    }

    private bool TryGetRarity(INamePlateUpdateHandler handler, ulong? localPlayerId, out string text, out TitleRarity rarity)
    {
        text = string.Empty;
        rarity = TitleRarity.Common;

        if (handler.NamePlateKind != NamePlateKind.PlayerCharacter || !handler.DisplayTitle)
            return false;
        if (!_configuration.ApplyToSelf && handler.GameObjectId == localPlayerId)
            return false;

        text = handler.InfoView.Title.TextValue;
        if (string.IsNullOrEmpty(text) || !_rarityTable.TryGet(text, out var info))
            return false;
        if (info.Rarity < _configuration.MinimumRarity || info.Rarity == TitleRarity.Common)
            return false;

        rarity = info.Rarity;
        return true;
    }

    public void Release()
    {
        _namePlateGui.OnNamePlateUpdate -= OnNamePlateUpdate;
        _namePlateGui.OnDataUpdate -= OnDataUpdate;
        _namePlateGui.RequestRedraw();
    }
}
