using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Service;
using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Domains.Contexts;
using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Zones.Contexts;

namespace LinkLynx.Engine.Service.Domains
{
    /// <summary>
    /// The domain manager's job is to manage the domain. It is responsible for creating and managing zones, as well as providing access to the domain's script group and zone group. The domain manager serves as the central point of control for the domain, allowing other components to interact with zones and scripts within the domain.
    /// </summary>
    public sealed class DomainManager : IDomainManager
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
        /// The factory for creating zones within the domain.
        /// </summary>
        private readonly IZoneFactory zoneFactory;

        /// <summary>
        /// The constructor for the DomainManager class. It initializes the domain script group, zone group, and zone factory.
        /// </summary>
        internal DomainManager(ILogger logger, IZoneFactory zoneFactory)
        {
            ScriptGroup = new DomainScriptGroup(logger, this);

            ZoneGroup = new ZoneGroup(logger, zoneFactory, this);

            this.zoneFactory = zoneFactory;
        }

        /// <summary>
        /// Creates a new zone within the domain.
        /// </summary>
        /// <param name="zoneID">The unique identifier for the zone.</param>
        /// <param name="zoneName">The name of the zone.</param>
        /// <returns>The newly created zone object.</returns>
        public ZoneObject CreateZone(ushort zoneID, string zoneName)
        {
            return zoneFactory.CreateEmptyZone(zoneID, zoneName, this);
        }

        /// <summary>
        /// Gets a zone by its unique identifier.
        /// </summary>
        /// <param name="zoneID">The unique identifier for the zone.</param>
        /// <returns>The zone object with the specified unique identifier.</returns>
        /// <remarks>Returns null if the zone does not exist.</remarks>
        public ZoneObject GetZone(ushort zoneID)
        {
            return ZoneGroup.GetZone(zoneID);
        }

        /// <summary>
        /// Gets a zone by its name.
        /// </summary>
        /// <param name="zoneName">The name of the zone.</param>
        /// <returns>The zone object with the specified name.</returns>
        /// <remarks>Returns null if the zone does not exist.</remarks>
        public ZoneObject GetZone(string zoneName)
        {
            return ZoneGroup.GetZone(zoneName);
        }

        /// <summary>
        /// Disposes of the complete Domain, including all rooms, zones and, scripts within the domain.
        /// </summary>
        public void Dispose()
        {
            ScriptGroup.Dispose();
            ZoneGroup.Dispose();
        }
    }
}
