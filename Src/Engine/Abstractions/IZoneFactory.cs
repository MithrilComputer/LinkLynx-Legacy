using LinkLynx.Implementations.Collections.Zones;
using LinkLynx.Implementations.Service.Domains;

namespace LinkLynx.Engine.Abstractions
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
