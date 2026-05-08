using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Implementations.Collections.Zones;

namespace LinkLynx.Core.Src.Implementations.Collections.Zones.Contexts
{
    /// <summary>
    /// A collection of ZoneObject instances.
    /// </summary>
    public sealed class ZoneGroup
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
        /// The ZoneGroup Constructor.
        /// </summary>
        /// <param name="logger"></param>
        public ZoneGroup(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Adds a ZoneObject to the ZoneGroup.
        /// </summary>
        public void AddZone(ZoneObject zone)
        {
            if (zone == null)
            {
                logger.Log($"[ZoneGroup] Warning: Attempted to add a null ZoneObject to ZoneGroup. Type: {zone.GetType().Name}");
                return;
            }

            if (zones.Contains(zone))
            {
                logger.Log($"[ZoneGroup] Warning: Attempted to add a ZoneObject that already exists in ZoneGroup. Zone Name: {zone.ZoneName}, Zone ID: {zone.ZoneID}");
                return;
            }

            zones.Add(zone);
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
    }
}
