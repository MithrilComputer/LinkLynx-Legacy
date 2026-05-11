using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Factories;
using LinkLynx.Engine.Rooms;
using LinkLynx.Engine.Zones;

namespace LinkLynx.Engine.Rooms.Factories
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
