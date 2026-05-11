using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Factories;
using LinkLynx.Engine.Service.Domains;
using LinkLynx.Engine.Zones;

namespace LinkLynx.Engine.Zones.Factories
{
    internal class ZoneFactory : IZoneFactory
    {
        private readonly ILogger logger;
        private readonly IRoomFactory roomFactory;

        public ZoneFactory(ILogger logger, IRoomFactory roomFactory)
        {
            this.logger = logger;
            this.roomFactory = roomFactory;
        }

        public ZoneObject CreateEmptyZone(ushort zoneID, string zoneName, DomainManager domain)
        {
            return new ZoneObject(zoneID, zoneName, domain, logger, roomFactory);
        }
    }
}
