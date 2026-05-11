using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Debuging.Utilities.Logging;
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

namespace LinkLynx.Wiring.Bootstraps.Implementations
{
    /// <summary>
    /// Provides methods to initialize and configure a default <see cref="ServiceProvider"/> instance  with a predefined
    /// set of services.
    /// </summary>
    /// <remarks>The <see cref="LinkLynxBootstrap"/> class is responsible for setting up a dependency
    /// injection  container with commonly used services, such as logging, signal dispatchers, page management,  and
    /// utility helpers. This class simplifies the process of creating a fully configured  <see cref="ServiceProvider"/>
    /// for use in applications.</remarks>
    public class LinkLynxBootstrap : ILinkLynxBootstrap
    {
        /// <summary>
        /// Creates and configures a default <see cref="ServiceProvider"/> instance with predefined services.
        /// </summary>
        public ServiceProvider CreateDefault(LinkLynxBuildOptions options)
        {
            ServiceCollection services = new ServiceCollection();

            // Logging
            services.AddSingleton<ILogger, ConsoleLogger>();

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
            services.AddSingleton<IJoinDispatcher, JoinDispatcher>();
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
