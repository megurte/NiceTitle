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
    private readonly Configuration _configuration;

    public NamePlateAntiFlash(IAddonLifecycle addonLifecycle, Configuration configuration)
    {
        _addonLifecycle = addonLifecycle;
        _configuration = configuration;
    }

    public void Initialize()
    {
        _addonLifecycle.RegisterListener(AddonEvent.PreRequestedUpdate, NamePlateAddon, OnPreRequestedUpdate);
    }

    private void OnPreRequestedUpdate(AddonEvent type, AddonArgs args)
    {
        if (!_configuration.Enabled || !_configuration.ReduceFlashing)
            return;

        var numbers = NamePlateNumberArray.Instance();
        if (numbers == null || numbers->DisableFixedFontResolution)
            return;

        numbers->DisableFixedFontResolution = true;
        ApplyTextFlags((AtkUnitBase*)args.Addon.Address);
    }

    private static void ApplyTextFlags(AtkUnitBase* addon)
    {
        foreach (var node in addon->UldManager.Nodes)
        {
            if (node.Value == null || node.Value->Type != NamePlateComponentNode || !node.Value->IsVisible())
                continue;

            var component = ((AtkComponentNode*)node.Value)->Component;
            var textNode = component->GetTextNodeById(NameTextNodeId);
            if (textNode == null || !textNode->IsVisible())
                continue;

            textNode->TextFlags = NameTextFlags;
        }
    }

    public void Release()
    {
        _addonLifecycle.UnregisterListener(AddonEvent.PreRequestedUpdate, NamePlateAddon, OnPreRequestedUpdate);
    }
}
