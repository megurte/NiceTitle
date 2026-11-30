using Dalamud.Plugin;
using DalamudInjector;
using NiceTitle.Models;
using NiceTitle.UI;
using WhichMount.ComponentInjector;

namespace NiceTitle;

#pragma warning disable CA1416

public class NiceTitlePlugin : IDalamudPlugin
{
    public string Name => "Nice Title";

    private readonly Configuration _configuration;
    private readonly ServiceInstaller _serviceInstaller;
    private readonly ServiceManager _service;
    private readonly ComponentContainer _container;

    public NiceTitlePlugin(IDalamudPluginInterface pluginInterface)
    {
        _configuration = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        _configuration.Initialize(pluginInterface);

        _serviceInstaller = new ServiceInstaller(pluginInterface);
        _service = _serviceInstaller.Service;
        _container = _service.Container;
        _container.BindInstance(this);
        _container.BindInstance(pluginInterface);
        _container.BindInstance(_configuration);

        _container.Bind<TitleRarityTable>();
        _container.Bind<TitleStyler>();
        _container.Bind<PlateDebugLog>();
        _container.Bind<NamePlateAntiFlash>();
        _container.Bind<NamePlateTitleColorizer>();
        _container.Bind<ConfigWindow>();
        _container.Bind<CommandHandler>();
    }

    public void Dispose()
    {
        _service.Dispose();
    }
}

#pragma warning restore CA1416
