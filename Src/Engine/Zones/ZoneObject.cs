using Independentsoft.Exchange;
using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Core.Src.Implementations.Collections.Rooms.Contexts;
using LinkLynx.Engine.Abstractions;
using LinkLynx.Implementations.Collections.Rooms;
using LinkLynx.Implementations.Collections.Zones.Contexts;
using LinkLynx.Implementations.Service.Domains;

namespace LinkLynx.Implementations.Collections.Zones
{
    /// <summary>
    /// The ZoneObject class represents a zone within the system, containing properties and methods to manage its state and associated logic and rooms.
    /// </summary>
    public class ZoneObject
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
        private readonly RoomGroup roomGroup; 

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
            this.roomFactory = roomFactory;
            roomGroup = new RoomGroup(logger);
        }

        /// <summary>
        /// Adds a <see cref="RoomObject"/> to this Zone.
        /// </summary>
        public RoomObject CreateRoom(ushort roomId, string roomName)
        {
            RoomObject newRoom = roomFactory.CreateEmptyRoom(roomId, roomName, this);

            if (newRoom == null)
            {
                logger.Log($"[ZoneObject, Name: {ZoneName}, ID: {ZoneID}] Warning: Can't add null Room, Type: {newRoom.GetType().Name}");
                return null;
            }

            roomGroup.AddRoom(newRoom);

            return newRoom;
        }

        /// <summary>
        /// Removes a <see cref="RoomObject"/> from this Zone.
        /// </summary>
        public void DestroyRoom(RoomObject room)
        {
            if (room == null)
            {
                logger.Log($"[ZoneObject, Name: {ZoneName}, ID: {ZoneID}] Warning: Can't remove null Room, Type: {room.GetType().Name}");
                return;
            }

            roomGroup.RemoveRoom(room);
        }

        /// <summary>
        /// Retrieves the room with the specified ID from the collection.
        /// </summary>
        /// <param name="id">The ID of the room to retrieve.</param>
        /// <returns>The matching RoomObject if found; otherwise, null.</returns>
        public RoomObject GetRoom(ushort id)
        {
            return roomGroup.GetRoom(id);
        }

        /// <summary>
        /// Retrieves a room with the specified name from the collection.
        /// </summary>
        /// <param name="name">The name of the room to retrieve.</param>
        /// <returns>The matching RoomObject if found; otherwise, null.</returns>
        public RoomObject GetRoom(string name)
        {
            return roomGroup.GetRoom(name);
        }
    }
}
