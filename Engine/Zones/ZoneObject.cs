using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Rooms.Factories;
using LinkLynx.Engine.Rooms.Contexts;
using LinkLynx.Engine.Service.Domains;
using LinkLynx.Engine.Zones.Contexts;

namespace LinkLynx.Engine.Zones
{
    /// <summary>
    /// The ZoneObject class represents a zone within the system, containing properties and methods to manage its state and associated logic and rooms.
    /// </summary>
    public sealed class ZoneObject : IDisposable
    {
        /// <summary>
        /// The name of the Zone.
        /// </summary>
        public string ZoneName { get; set; }

        /// <summary>
        /// The unique ID of the Zone.
        /// </summary>
        public ushort ZoneID { get; set; }

        /// <summary>
        /// The top level Domain.
        /// </summary>
        public DomainManager DomainManager { get; }

        /// <summary>
        /// The <see cref="ZoneScriptGroup"/> assigned to this zone.
        /// </summary>
        public ZoneScriptGroup ScriptGroup { get; }

        /// <summary>
        /// A list of all instantiated rooms contained within this zone.
        /// </summary>
        public RoomGroup RoomGroup { get; }

        /// <summary>
        /// The logger instance for logging messages.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The factory for creating rooms within this zone.
        /// </summary>
        private readonly IRoomFactory roomFactory;

        /// <summary>
        /// The constructor for the ZoneObject.
        /// </summary>
        internal ZoneObject(ushort zoneId, string name, DomainManager domainManager, ILogger logger, IRoomFactory roomFactory)
        {
            ZoneID = zoneId;
            ZoneName = name;
            DomainManager = domainManager;

            this.logger = logger;

            RoomGroup = new RoomGroup(logger, roomFactory, this);
            ScriptGroup = new ZoneScriptGroup(logger, this);
        }

        /// <summary>
        /// Disposes of the ZoneObject, including its ScriptGroup and RoomGroup.
        /// </summary>
        public void Dispose()
        {
            ScriptGroup.Dispose();
            RoomGroup.Dispose();
        }
    }
}
