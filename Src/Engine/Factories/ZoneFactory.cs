using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Engine.Abstractions;
using LinkLynx.Implementations.Collections.Zones;
using LinkLynx.Implementations.Service.Domains;

namespace LinkLynx.Engine.Factories
{
    internal class ZoneFactory : IZoneFactory
    {
        private readonly ILogger logger;

        public ZoneFactory(ILogger logger) 
        {
            this.logger = logger;
        }

        public ZoneObject CreateEmptyZone(ushort zoneID, string zoneName, DomainManager domain)
        {
            return new ZoneObject(zoneID, zoneName, domain, logger);
        }
    }
}
