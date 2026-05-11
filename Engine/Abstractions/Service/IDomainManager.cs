using LinkLynx.Engine.Domains.Contexts;
using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Zones.Contexts;

namespace LinkLynx.Engine.Abstractions.Service
{
    /// <summary>
    /// The DomainManager is responsible for managing the overall state of the domain, including its zones and scripts. It provides methods to create and retrieve zones, as well as access to the domain's script group and zone group.
    /// </summary>
    public interface IDomainManager : IDisposable
    {
        /// <summary>
        /// All the domain's scripts are stored in the domain script group.
        /// </summary>
        public DomainScriptGroup ScriptGroup { get; }

        /// <summary>
        /// The zone group is responsible for managing all the zones within the domain.
        /// </summary>
        public ZoneGroup ZoneGroup { get; }

        /// <summary>
        /// Creates a new zone within the domain.
        /// </summary>
        /// <param name="zoneID">The unique identifier for the zone.</param>
        /// <param name="zoneName">The name of the zone.</param>
        /// <returns>The newly created zone object.</returns>
        public ZoneObject CreateZone(ushort zoneID, string zoneName);

        /// <summary>
        /// Gets a zone by its unique identifier.
        /// </summary>
        /// <param name="zoneID">The unique identifier for the zone.</param>
        /// <returns>The zone object with the specified unique identifier.</returns>
        /// <remarks>Returns null if the zone does not exist.</remarks>
        public ZoneObject GetZone(ushort zoneID);

        /// <summary>
        /// Gets a zone by its name.
        /// </summary>
        /// <param name="zoneName">The name of the zone.</param>
        /// <returns>The zone object with the specified name.</returns>
        /// <remarks>Returns null if the zone does not exist.</remarks>
        public ZoneObject GetZone(string zoneName);
    }
}
