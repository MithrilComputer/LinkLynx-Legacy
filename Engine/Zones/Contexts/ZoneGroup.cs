using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Zones.Contexts
{
    /// <summary>
    /// A collection of ZoneObject instances.
    /// </summary>
    public sealed class ZoneGroup : IDisposable
    {
        /// <summary>
        /// The zones contained in the ZoneGroup.
        /// </summary>
        private readonly List<ZoneObject> zones = new List<ZoneObject>();

        /// <summary>
        /// A logger instance for logging within the zone group.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The main factory for creating zones within the ZoneGroup.
        /// </summary>
        private readonly IZoneFactory zoneFactory;

        /// <summary>
        /// the parent domain that contains this ZoneGroup.
        /// </summary>
        private readonly DomainManager parentDomain;

        /// <summary>
        /// The ZoneGroup Constructor.
        /// </summary>
        internal ZoneGroup(ILogger logger, IZoneFactory zoneFactory, DomainManager parentDomain)
        {
            this.logger = logger;
            this.zoneFactory = zoneFactory;
            this.parentDomain = parentDomain;
        }

        /// <summary>
        /// Adds a ZoneObject to the ZoneGroup.
        /// </summary>
        public ZoneObject CreateNewZone(ushort zoneID, string zoneName)
        {
            ZoneObject newZone = zoneFactory.CreateEmptyZone(zoneID, zoneName, parentDomain);

            zones.Add(newZone);

            return newZone;
        }

        /// <summary>
        /// Removes a ZoneObject from the ZoneGroup.
        /// </summary>
        public void RemoveZone(ZoneObject zone)
        {
            if (zone == null)
            {
                logger.Log($"[ZoneGroup] Warning: Attempted to remove a null ZoneObject from ZoneGroup. Type: {zone.GetType().Name}");
                return;
            }

            if (!zones.Contains(zone))
            {
                logger.Log($"[ZoneGroup] Warning: Attempted to remove a ZoneObject that does not exist in ZoneGroup. Zone Name: {zone.ZoneName}, Zone ID: {zone.ZoneID}");

                return;
            }

            zones.Remove(zone);
        }

        public ZoneObject GetZone(ushort zoneID)
        {
            foreach (ZoneObject zone in zones)
            {
                if (zone.ZoneID == zoneID)
                    return zone;
            }

            logger.Log($"[ZoneGroup] Warning: Attempted to get a ZoneObject with ID: {zoneID} that does not exist in ZoneGroup.");

            return null;
        }

        public ZoneObject GetZone(string zoneName)
        {
            foreach (ZoneObject zone in zones)
            {
                if (zone.ZoneName == zoneName)
                    return zone;
            }

            logger.Log($"[ZoneGroup] Warning: Attempted to get a ZoneObject with Name: {zoneName} that does not exist in ZoneGroup.");

            return null;
        }

        public void Dispose()
        {
            foreach (ZoneObject zone in zones)
            {
                zone.Dispose();
            }

            zones.Clear();
        }
    }
}
