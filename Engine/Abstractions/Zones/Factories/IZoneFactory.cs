using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Abstractions.Zones.Factories
{
    /// <summary>
    /// Defines a factory for creating empty ZoneObject instances.
    /// </summary>
    internal interface IZoneFactory
    {
        /// <summary>
        /// Creates and returns a new, empty ZoneObject instance.
        /// </summary>
        /// <returns>A new ZoneObject with no data or configuration.</returns>
        ZoneObject CreateEmptyZone(ushort zoneID, string zoneName, DomainManager domain);
    }
}
