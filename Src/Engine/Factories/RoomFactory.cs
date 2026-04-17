using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Engine.Abstractions;
using LinkLynx.Implementations.Collections.Rooms;
using LinkLynx.Implementations.Collections.Zones;

namespace LinkLynx.Engine.Factories
{
    internal class RoomFactory : IRoomFactory
    {
        private readonly ILogger logger;

        public RoomFactory(ILogger logger)
        {
            this.logger = logger;
        }

        public RoomObject CreateEmptyRoom(ushort roomID, string roomName, ZoneObject parentZone)
        {
            return new RoomObject(roomID, roomName, parentZone, logger);
        }
    }
}
