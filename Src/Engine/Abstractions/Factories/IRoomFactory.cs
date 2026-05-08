using LinkLynx.Implementations.Collections.Rooms;
using LinkLynx.Implementations.Collections.Zones;

namespace LinkLynx.Engine.Abstractions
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
