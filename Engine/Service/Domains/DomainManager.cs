using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Factories;
using LinkLynx.Engine.Domains.Contexts;
using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Zones.Contexts;

namespace LinkLynx.Engine.Service.Domains
{
    public class DomainManager
    {
        public DomainScriptGroup ScriptGroup { get; }

        public ZoneGroup ZoneGroup { get; }

        private readonly IZoneFactory zoneFactory;

        internal DomainManager(ILogger logger, IZoneFactory zoneFactory)
        {
            ScriptGroup = new DomainScriptGroup(logger);

            ZoneGroup = new ZoneGroup(logger);

            this.zoneFactory = zoneFactory;
        }

        public ZoneObject CreateZone(ushort zoneID, string zoneName)
        {
            return zoneFactory.CreateEmptyZone(zoneID, zoneName, this);
        }

        public ZoneObject GetZone(ushort zoneID)
        {
            return ZoneGroup.GetZone(zoneID);
        }

        public ZoneObject GetZone(string zoneName)
        {
            return ZoneGroup.GetZone(zoneName);
        }
    }
}
