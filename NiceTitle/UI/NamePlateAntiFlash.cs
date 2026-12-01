using System.Collections.Generic;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Arrays;
using FFXIVClientStructs.FFXIV.Component.GUI;
using WhichMount.ComponentInjector;

namespace NiceTitle.UI;

// REMINDER FOR FUTURE!
// Same trick as Honorific - with fixed font resolution the game rebakes a nameplate's text texture on every
// text change, which shows as a blank frame. Turning it off and flagging the text nodes keeps changes flicker-free
public unsafe class NamePlateAntiFlash : IInitializable, IPluginComponent
{
    private const string NamePlateAddon = "NamePlate";
    private const NodeType NamePlateComponentNode = (NodeType)1001;
    private const uint NameTextNodeId = 3;
    private const TextFlags NameTextFlags =
        TextFlags.Edge | TextFlags.Glare | TextFlags.MultiLine | (TextFlags)0x1000 | (TextFlags)0x4000 | (TextFlags)0x8000;

    private readonly IAddonLifecycle _addonLifecycle;
    private readonly IFramework _framework;
    private readonly IGameGui _gameGui;
    private readonly Configuration _configuration;
    private readonly Dictionary<nint, TextFlags> _originalTextFlags = new();

    private bool _ownsFontFlag;

    public NamePlateAntiFlash(IAddonLifecycle addonLifecycle, IFramework framework, IGameGui gameGui, Configuration configuration)
    {
        _addonLifecycle = addonLifecycle;
        _framework = framework;
        _gameGui = gameGui;
        _configuration = configuration;
    }

    public void Initialize()
    {
        _addonLifecycle.RegisterListener(AddonEvent.PreRequestedUpdate, NamePlateAddon, OnPreRequestedUpdate);
    }

    private void OnPreRequestedUpdate(AddonEvent type, AddonArgs args)
    {
        if (!_configuration.Enabled || !_configuration.ReduceFlashing)
        {
            if (_ownsFontFlag)
                Restore();
            return;
        }

        var numbers = NamePlateNumberArray.Instance();
        if (numbers == null || numbers->DisableFixedFontResolution)
            return;

        numbers->DisableFixedFontResolution = true;
        _ownsFontFlag = true;
        ApplyTextFlags((AtkUnitBase*)args.Addon.Address);
    }

    private void ApplyTextFlags(AtkUnitBase* addon)
    {
        foreach (var address in NameTextNodes(addon))
        {
            var textNode = (AtkTextNode*)address;
            _originalTextFlags.TryAdd(address, textNode->TextFlags);
            textNode->TextFlags = NameTextFlags;
        }
    }

    private void Restore()
    {
        var addon = (AtkUnitBase*)_gameGui.GetAddonByName(NamePlateAddon).Address;
        if (addon != null)
        {
            foreach (var address in NameTextNodes(addon))
            {
                if (_originalTextFlags.TryGetValue(address, out var original))
                    ((AtkTextNode*)address)->TextFlags = original;
            }
        }

        var numbers = NamePlateNumberArray.Instance();
        if (numbers != null && _ownsFontFlag)
        {
            numbers->DisableFixedFontResolution = false;
            numbers->ForceNamePlateRebake = true;
        }

        _originalTextFlags.Clear();
        _ownsFontFlag = false;
    }

    private static List<nint> NameTextNodes(AtkUnitBase* addon)
    {
        var result = new List<nint>();
        foreach (var node in addon->UldManager.Nodes)
        {
            if (node.Value == null || node.Value->Type != NamePlateComponentNode || !node.Value->IsVisible())
                continue;

            var textNode = ((AtkComponentNode*)node.Value)->Component->GetTextNodeById(NameTextNodeId);
            if (textNode != null && textNode->IsVisible())
                result.Add((nint)textNode);
        }
        return result;
    }

    public void Release()
    {
        _addonLifecycle.UnregisterListener(AddonEvent.PreRequestedUpdate, NamePlateAddon, OnPreRequestedUpdate);
        if (!_ownsFontFlag)
            return;

        if (_framework.IsInFrameworkUpdateThread)
            Restore();
        else
            _framework.RunOnFrameworkThread(Restore);
    }
}
