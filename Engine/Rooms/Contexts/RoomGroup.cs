using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Rooms.Factories;
using LinkLynx.Engine.Zones;

namespace LinkLynx.Engine.Rooms.Contexts
{
    /// <summary>
    /// The RoomGroup class manages a collection of <see cref="RoomObject"/> instances, providing methods to add, remove, and retrieve rooms by name or ID.
    /// </summary>
    public sealed class RoomGroup : IDisposable
    {
        /// <summary>
        /// The rooms contained in the RoomGroup.
        /// </summary>
        private readonly List<RoomObject> rooms = new List<RoomObject>();

        /// <summary>
        /// A factory for creating rooms within the RoomGroup.
        /// </summary>
        private readonly IRoomFactory roomFactory;

        /// <summary>
        /// Logger instance for logging purposes. :D
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The parent zone that contains this RoomGroup.
        /// </summary>
        private readonly ZoneObject parentZone;

        /// <summary>
        /// The constructor for a <see cref="RoomGroup"/>.
        /// </summary>
        internal RoomGroup(ILogger logger, IRoomFactory roomFactory, ZoneObject parentZone)
        {
            this.logger = logger;
            this.roomFactory = roomFactory;
            this.parentZone = parentZone;
        }

        /// <summary>
        /// Adds a <see cref="RoomObject"/> to the RoomGroup.
        /// </summary>
        public RoomObject CreateNewRoom(ushort roomID, string roomName)
        {
            RoomObject newRoom = roomFactory.CreateEmptyRoom(roomID, roomName, parentZone);

            rooms.Add(newRoom);

            return newRoom;
        }

        /// <summary>
        /// Removes a <see cref="RoomObject"/> from the RoomGroup.
        /// </summary>
        public void RemoveRoom(RoomObject room)
        {
            if (room == null)
            {
                logger.Log($"[RoomGroup] Cannot remove a null RoomObject from the RoomGroup: {room.GetType().Name}");
                return;
            }

            if (!rooms.Contains(room))
            {
                logger.Log($"[RoomGroup] Warning: Cant remove Room '{room.RoomName}' with ID '{room.RoomID}' as it does not exist in the RoomGroup.");
                return;
            }

            rooms.Remove(room);
        }

        /// <summary>
        /// Gets a <see cref="RoomObject"/> from the RoomGroup by its name.
        /// </summary>
        public RoomObject GetRoom(string roomName)
        {
            foreach (RoomObject room in rooms)
            {
                if (room.RoomName == roomName)
                {
                    return room;
                }
            }

            logger.Log($"[RoomGroup] Warning: Room with name '{roomName}' not found in RoomGroup.");

            return null;
        }

        /// <summary>
        /// Gets a <see cref="RoomObject"/> from the RoomGroup by its ID.
        /// </summary>
        public RoomObject GetRoom(ushort roomID)
        {
            foreach (RoomObject room in rooms)
            {
                if (room.RoomID == roomID)
                {
                    return room;
                }
            }

            logger.Log($"[RoomGroup] Warning: Room with ID '{roomID}' not found in RoomGroup.");

            return null;
        }

        public void Dispose()
        {
            foreach (RoomObject room in rooms)
            {
                room.Dispose();
            }

            rooms.Clear();
        }
    }
}
