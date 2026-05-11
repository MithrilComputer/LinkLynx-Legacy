using LinkLynx.Engine.Rooms;
using LinkLynx.Engine.Zones;

namespace LinkLynx.Engine.Abstractions.Rooms.Factories
{
    /// <summary>
    /// Defines a factory for creating empty RoomObject instances.
    /// </summary>
    internal interface IRoomFactory
    {
        /// <summary>
        /// Creates and returns a new, empty room instance.
        /// </summary>
        /// <returns>A RoomObject representing the newly created empty room.</returns>
        RoomObject CreateEmptyRoom(ushort roomID, string roomName, ZoneObject parentZone);
    }
}
