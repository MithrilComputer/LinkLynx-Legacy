using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Domain.Factories;
using LinkLynx.Engine.Abstractions.Rooms.Factories;
using LinkLynx.Engine.Abstractions.Service;
using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Domains.Factories;
using LinkLynx.Engine.Rooms.Factories;
using LinkLynx.Engine.Service.Domains;
using LinkLynx.Engine.Zones.Factories;
using LinkLynx.Options;
using LinkLynx.PublicAPI.Interfaces;
using LinkLynx.SignalRouting.Abstractions.Collections.Dispatchers;
using LinkLynx.SignalRouting.Abstractions.Collections.Pools;
using LinkLynx.SignalRouting.Abstractions.Collections.Registries;
using LinkLynx.SignalRouting.Abstractions.Utility.Dispatching;
using LinkLynx.SignalRouting.Abstractions.Utility.Factories;
using LinkLynx.SignalRouting.Abstractions.Utility.Helpers;
using LinkLynx.SignalRouting.Implementations.Collections.Dispatchers.SimpleSignals;
using LinkLynx.SignalRouting.Implementations.Collections.Pools;
using LinkLynx.SignalRouting.Implementations.Collections.Registries;
using LinkLynx.SignalRouting.Implementations.Utility.Dispatching;
using LinkLynx.SignalRouting.Implementations.Utility.Factories;
using LinkLynx.SignalRouting.Implementations.Utility.Helpers;
using LinkLynx.Wiring.Abstractions.Engine;
using LinkLynx.Wiring.Bootstraps.Interfaces;
using LinkLynx.Wiring.DI;
using LinkLynx.Wiring.Engine.Implementations;

namespace LinkLynx.Tests.GeneralFixtures
{
    internal class TestBootStrap : ILinkLynxBootstrap
    {
        public ServiceProvider CreateDefault(LinkLynxBuildOptions options)
        {
            ServiceCollection services = new ServiceCollection();

            // Logging
            services.AddSingleton<ILogger, TestLogger>();

            // Helpers
            services.AddSingleton<IEnumHelper, EnumHelper>();
            services.AddSingleton<ISignalHelper, SignalHelper>();
            services.AddSingleton<IJoinDispatcher, JoinDispatcher>();

            // Registries
            services.AddSingleton<IEnumSignalTypeRegistry, EnumSignalTypeRegistry>();
            services.AddSingleton<IPanelScriptRegistry, PanelScriptRegistry>();
            services.AddSingleton<ISimpleReversePanelScriptRegistry, SimpleReversePanelScriptRegistry>();

            // Pools
            services.AddSingleton<IPanelScriptGroupPool, PanelScriptGroupPool>();
            services.AddSingleton<IPanelPool, PanelPool>();

            // Dispatchers
            services.AddSingleton<IAnalogJoinDispatcher, AnalogDispatcher>();
            services.AddSingleton<IDigitalJoinDispatcher, DigitalDispatcher>();
            services.AddSingleton<ISerialJoinDispatcher, SerialDispatcher>();

            // Wiring / engine
            services.AddSingleton<IAutoJoinRegistrar, AutoJoinRegistrar>();
            services.AddSingleton<IJoinInstanceRouter, JoinInstanceRouter>();
            services.AddSingleton<IAutoRegisterScanner, AutoRegisterScanner>();

            // Factories
            services.AddSingleton<IPageScriptFactory, PageScriptFactory>();
            services.AddSingleton<IPanelScriptGroupFactory, PanelScriptGroupFactory>();

            //LinkLynx
            services.AddSingleton(options);
            services.AddSingleton<ILinkLynx, PublicAPI.Implementations.LinkLynx>();

            //Engine
            services.AddSingleton<IZoneFactory, ZoneFactory>();
            services.AddSingleton<IRoomFactory, RoomFactory>();
            services.AddSingleton<IDomainFactory, DomainFactory>();
            services.AddSingleton<IDomainManager, DomainManager>();

            return services.BuildServiceProvider();
        }
    }
}
