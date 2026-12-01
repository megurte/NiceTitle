using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using DalamudInjector;

#pragma warning disable CA1416

namespace NiceTitle;

public class ServiceInstaller
{
    public readonly ServiceManager Service;

    public ServiceInstaller(IDalamudPluginInterface pluginInterface)
    {
        Service = new ServiceManager();
        Service.AddExistingService(pluginInterface);
        Service.AddExistingService(pluginInterface.UiBuilder);
        Service.AddDalamudService<IDataManager>(pluginInterface);
        Service.AddDalamudService<IObjectTable>(pluginInterface);
        Service.AddDalamudService<INamePlateGui>(pluginInterface);
        Service.AddDalamudService<IAddonLifecycle>(pluginInterface);
        Service.AddDalamudService<IFramework>(pluginInterface);
        Service.AddDalamudService<IGameGui>(pluginInterface);
        Service.AddDalamudService<IPluginLog>(pluginInterface);
        Service.AddDalamudService<IChatGui>(pluginInterface);
        Service.AddDalamudService<ICommandManager>(pluginInterface);
        Service.CreateProvider();
    }
}

#pragma warning restore CA1416
